using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication2_sql.Services;

namespace WebApplication2_sql.Controllers
{
    public class AiAssistantController : Controller
    {
        private readonly IOrderAssistantService _assistantService;

        public AiAssistantController(IOrderAssistantService assistantService)
        {
            _assistantService = assistantService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return BadRequest(new { error = "Message is required." });
            }

            var answer = await _assistantService.AskAsync(message);

            return Json(new
            {
                question = message,
                answer = answer
            });
        }
    }
}
