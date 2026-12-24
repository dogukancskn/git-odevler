using System;
using KnowledgeBaseMvc.Models;

namespace KnowledgeBaseMvc.Services;

public class ArticleService : IArticleService
{

    private readonly List<Category> _categories =
    [
        new Category(1, "Network"),
        new Category(2, "Software"),
        new Category(3, "Hardware"),
        new Category(4, "Account")
    ];

    private readonly List<Article> _articles =
    [
        new Article(
            1,
            "VPN bağlantısı nasıl kurulur?",
            "VPN bağlantısı kurulum adımları.",
            "VPN bağlantısı için öncelikle uygun bir VPN uygulaması kurulmalıdır.",
            1,
            new DateOnly(2026, 12, 20)
        ),

        new Article(
            2,
            "<b>Dikkat</b> yeni VPN",
            "Yeni VPN sistemi hakkında bilgilendirme.",
            "Yeni VPN sistemi kullanıma açılmıştır.",
            1,
            new DateOnly(2026, 12, 21)
        ),

        new Article(
            3,
            "DNS sorunları nasıl çözülür?",
            "DNS bağlantı sorunlarının çözümü.",
            "DNS ayarları kontrol edilerek bağlantı sorunları giderilebilir.",
            1,
            new DateOnly(2026, 12, 22)
        ),

        new Article(
            4,
            "Windows güncelleme hatası",
            "Windows güncelleme problemlerinin çözümü.",
            "Güncelleme önbelleği temizlenerek sorun giderilebilir.",
            2,
            new DateOnly(2026, 12, 18)
        ),

        new Article(
            5,
            "Uygulama açılmıyor",
            "Uygulama açılış sorunları.",
            "Uygulama yeniden yüklenerek sorun çözülebilir.",
            2,
            new DateOnly(2026, 12, 19)
        ),

        new Article(
            6,
            "Yazıcı kağıt sıkıştırıyor",
            "Yazıcı kağıt sıkışması sorunu.",
            "Yazıcının kağıt yolu kontrol edilmelidir.",
            3,
            new DateOnly(2026, 12, 17)
        ),

        new Article(
            7,
            "Yazıcı sürücüsü kurulumu",
            "Yazıcı sürücüsünün kurulumu.",
            "Üreticinin resmi sitesinden uygun sürücü indirilmelidir.",
            3,
            new DateOnly(2026, 12, 16)
        ),

        new Article(
            8,
            "Hesap kilitlendi",
            "Kilitlenen kullanıcı hesabı hakkında.",
            "Hesap kilidinin kaldırılması için yöneticiyle iletişime geçilmelidir.",
            4,
            new DateOnly(2026, 12, 15)
        ),

        new Article(
            9,
            "Güvenlik testi",
            "HTML ve JavaScript içerik testi.",
            "<script>alert('x')</script>",
            2,
            new DateOnly(2026, 12, 23)
        )
    ];


    public Article? GetArticleById(int id)
    {
        return _articles.FirstOrDefault(a => a.Id == id);
    }

    public List<Article> GetArticles()
    {
        return _articles;
    }

    public List<Article> GetArticlesByCategoryId(int categoryId)
    {
        return _articles
            .Where(a => a.CategoryId == categoryId)
            .ToList();
    }

    public List<Category> GetCategories()
    {
        return _categories;
    }

    public Category? GetCategoryById(int id)
    {
        return _categories.FirstOrDefault(c => c.Id == id);
    }
}
