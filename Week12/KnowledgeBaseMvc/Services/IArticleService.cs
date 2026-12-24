using KnowledgeBaseMvc.Models;

namespace KnowledgeBaseMvc.Services;

public interface IArticleService
{
    List<Category> GetCategories();
    Category? GetCategoryById(int id);
    List<Article> GetArticles();
    List<Article> GetArticlesByCategoryId(int categoryId);
    Article? GetArticleById(int id);
}
