using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication2_sql.Models;
using WebApplication2_sql.Models.Repositories;

namespace WebApplication2_sql.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CategoryController : Controller
    {
        readonly ICategorieRepository CategoryRepository;
        readonly IProductRepository ProductRepository;

        public CategoryController(ICategorieRepository categorieRepository, IProductRepository productRepository)
        {
            CategoryRepository = categorieRepository;
            ProductRepository = productRepository;
        }
        // GET: CategoryController
        [AllowAnonymous]
        public ActionResult Index()
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var Categories = CategoryRepository.GetAll();
            return View(Categories);
        }

        // GET: CategoryController/Details/5
        [AllowAnonymous]
        public ActionResult Details(int id)
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var category = CategoryRepository.GetById(id);
            return View(category);
        }

        // GET: CategoryController/Create
        public ActionResult Create()
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category model)
        {
            CategoryRepository.Add(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Edit/5
        public ActionResult Edit(int id)
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var category = CategoryRepository.GetById(id);
            return View(category);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Category model)
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            CategoryRepository.Update(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Delete/5
        public ActionResult Delete(int id)
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var category = CategoryRepository.GetById(id);
            return View(category);
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            var categories = CategoryRepository.GetAll();
            ViewData["Categories"] = categories;
            var productwithCateg = ProductRepository.GetProductsByCategID(id);
            if(productwithCateg.Count > 0)
            {
                ModelState.AddModelError("", "Cannot delete category with associated products.");
                var category = CategoryRepository.GetById(id);
                return View(category);
            }
            CategoryRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
