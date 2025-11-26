using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication2_sql.Models;
using WebApplication2_sql.Models.Repositories;

namespace WebApplication2_sql.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        readonly IProductRepository ProductRepository;
        readonly ICategorieRepository CategRepository;
        readonly IContactMessageRepository ContactRepository;
        public HomeController(IProductRepository productRepository, ICategorieRepository categoryRepository, IContactMessageRepository contactRepository, ILogger<HomeController> logger)
        {
            _logger = logger;
            ProductRepository = productRepository;
            CategRepository = categoryRepository;
            ContactRepository = contactRepository;
        }

        public IActionResult Index(int? categoryId, int page = 1)
        {
            var categories2 = CategRepository.GetAll();
            ViewData["Categories"] = categories2;
            int pageSize = 10; // Nombre de produits par page
            var categories = CategRepository.GetAll();
            // Passer les catégories à la vue
            ViewData["Categories"] = categories;
            // Récupérer les produits en fonction de categoryId, s'il est spécifié
            IQueryable<Product> productsQuery = ProductRepository.GetAllProducts();
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId);
            }
            // Pagination
            var totalProducts = productsQuery.Count();
            var products = productsQuery.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.CategoryId = categoryId; // Passer categoryId à la vue
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {
            if (!ModelState.IsValid)
                return View(model);

            ContactRepository.Add(model);
            TempData["ContactSuccess"] = "Merci, votre message a bien été envoyé.";
            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
