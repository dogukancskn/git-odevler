using KnowledgeBaseMvc.Models;
using KnowledgeBaseMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeBaseMvc.Controllers
{
    public class CategoriesController(IArticleService articleService) : Controller
    {
        // GET: CategoriesController
        public IActionResult Index()
        {
            var categories = articleService.GetCategories();

            return View(categories);
        }

        public IActionResult Details(int id)
        {
            var category = articleService.GetCategoryById(id);

            if (category is null)
            {
                return NotFound();
            }
            var articles = articleService.GetArticlesByCategoryId(id);

            var viewModel = new CategoryDetailsViewModel
            {
                CategoryName = category.Name,
                Articles = articles
            };

            return View(viewModel);
        }

    }
}
