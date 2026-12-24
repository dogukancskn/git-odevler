using KnowledgeBaseMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeBaseMvc.Controllers
{
    public class ArticlesController(IArticleService articleService) : Controller
    {

        // GET: ArticlesController
        public IActionResult Index(int? categoryId)
        {
            var articles = categoryId.HasValue
                ? articleService.GetArticlesByCategoryId(categoryId.Value)
                : articleService.GetArticles();
            return View(articles);
        }

        public IActionResult Details(int id)
        {
            var article = articleService.GetArticleById(id);

            if (article is null)
            {
                return NotFound();
            }

            return View(article);
        }

    }
}
