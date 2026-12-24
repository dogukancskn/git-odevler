namespace KnowledgeBaseMvc.Models;

public record Article(
    int Id,
    string Title,
    string Summary,
    string Content,
    int CategoryId,
    DateOnly PublishedOn
);
