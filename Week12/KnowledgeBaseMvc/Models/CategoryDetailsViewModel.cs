using System;

namespace KnowledgeBaseMvc.Models;

public class CategoryDetailsViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public List<Article> Articles { get; set; } = [];
}
