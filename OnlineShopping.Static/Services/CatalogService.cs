using System.Net.Http.Json;
using OnlineShopping.Static.Models;

namespace OnlineShopping.Static.Services;

public class SiteConfig
{
    public string Whatsapp { get; set; } = "";
}

public class CatalogService
{
    private readonly HttpClient http;
    private List<Product> products = new();
    private List<Category> categories = new();
    private bool loaded;

    public CatalogService(HttpClient http) => this.http = http;

    public string WhatsAppPhone { get; private set; } = "";

    public async Task LoadAsync()
    {
        if (loaded) return;

        var v = DateTime.UtcNow.Ticks;   // то браузер файли кӯҳнаро нигоҳ надорад
        try
        {
            products = await http.GetFromJsonAsync<List<Product>>($"data/products.json?v={v}") ?? new();
            categories = await http.GetFromJsonAsync<List<Category>>($"data/categories.json?v={v}") ?? new();
            var cfg = await http.GetFromJsonAsync<SiteConfig>($"data/config.json?v={v}");
            WhatsAppPhone = new string((cfg?.Whatsapp ?? "").Where(char.IsDigit).ToArray());
        }
        catch
        {
        }

        foreach (var p in products) p.ImageUrl = p.ImageUrl?.TrimStart('/');
        loaded = true;
    }

    public IReadOnlyList<Product> All => products;
    public IReadOnlyList<Category> Categories => categories;

    public List<Product> SaleItems => products.Where(p => p.OldPrice != null && !p.IsNew).ToList();
    public List<Product> NewItems => products.Where(p => p.IsNew).ToList();

    public Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);
    public Category? GetCategory(int id) => categories.FirstOrDefault(c => c.Id == id);
    public List<Product> GetByCategory(int id) => products.Where(p => p.CategoryId == id).ToList();

    public List<Product> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return new();

        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return products
            .Where(p => words.All(w => p.Name.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}
