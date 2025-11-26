using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebApplication2_sql.Models;

namespace WebApplication2_sql.Services
{
    public interface IOrderAssistantService
    {
        Task<string> AskAsync(string question);
    }

    public class OrderAssistantService : IOrderAssistantService
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public OrderAssistantService(
            AppDbContext db,
            IHttpClientFactory httpClientFactory,
            IConfiguration config)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        public async Task<string> AskAsync(string question)
        {
            // 1) Récupérer les dernières commandes avec leurs Items
            var orders = await _db.Orders
                .OrderByDescending(o => o.OrderDate)
                .Include(o => o.Items)
                .Take(20)
                .ToListAsync();

            // 2) Récupérer tous les produits + catégories
            var products = await _db.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .ToListAsync();

            // 3) Construire le contexte texte à envoyer à l'IA
            var sb = new StringBuilder();

            // --- Bloc commandes ---
            sb.AppendLine("=== Commandes récentes ===");
            foreach (var o in orders)
            {
                sb.AppendLine(
                    $"Commande #{o.Id} | Date: {o.OrderDate:yyyy-MM-dd HH:mm} | Client: {o.CustomerName} | Total: {o.TotalAmount}");

                if (o.Items != null)
                {
                    foreach (var item in o.Items)
                    {
                        sb.AppendLine(
                            $"  - Produit: {item.ProductName}, Quantité: {item.Quantity}, PrixUnitaire: {item.Price}");
                    }
                }
            }

            sb.AppendLine();
            // --- Bloc catalogue produits ---
            sb.AppendLine("=== Catalogue des produits ===");
            foreach (var p in products)
            {
                var catName = p.Category != null ? p.Category.CategoryName : "Sans catégorie";
                sb.AppendLine(
                    $"ProduitId: {p.ProductId}, Nom: {p.Name}, Prix: {p.Price}, Stock: {p.QteStock}, Catégorie: {catName}");
            }

            var systemPrompt =
                "Tu es un assistant de gestion pour un magasin de fruits. " +
                "On te donne deux blocs de données : (1) les commandes récentes, (2) le catalogue complet des produits avec leurs catégories. " +
                "Utilise le bloc 'Commandes récentes' pour répondre aux questions sur les ventes, " +
                "et le bloc 'Catalogue des produits' pour répondre aux questions sur la liste de tous les produits, leurs noms, prix, stocks et catégories. " +
                "Quand l'utilisateur demande une liste de produits, réponds clairement (par exemple en puces). " +
                "Réponds toujours en français, de manière courte et claire. " +
                "Si la question demande quelque chose qui ne peut pas être déduit de ces données, dis-le simplement.";

            var payload = new
            {
                model = "gpt-4.1-mini",
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new
                    {
                        role = "user",
                        content = $"Question : {question}\n\nDonnées :\n{sb}"
                    }
                }
            };

            var client = _httpClientFactory.CreateClient("OpenAI");
            var apiKey = _config["OpenAI:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                return "Clé OpenAI manquante dans la configuration.";

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            var json = JsonSerializer.Serialize(payload);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("chat/completions", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return $"Erreur de l'API OpenAI : {response.StatusCode} - {errorText}";
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            var answer = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return answer ?? "Je n'ai pas pu générer de réponse.";
        }
    }
}
