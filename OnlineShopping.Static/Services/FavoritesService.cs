using OnlineShopping.Static.Models;

namespace OnlineShopping.Static.Services;

public class FavoritesService
{
    private const string Key = "favorites";

    private readonly List<Product> items = new();
    private readonly LocalStore store;
    private readonly CatalogService catalog;

    public FavoritesService(LocalStore store, CatalogService catalog)
    {
        this.store = store;
        this.catalog = catalog;
    }

    public IReadOnlyList<Product> Items => items;

    public event Action? Changed;

    public bool IsFavorite(int productId) => items.Any(p => p.Id == productId);

    public async Task InitAsync()
    {
        var ids = await store.GetAsync<List<int>>(Key);
        if (ids is null) return;

        foreach (var id in ids)
        {
            var p = catalog.GetById(id);
            if (p is not null && !IsFavorite(id)) items.Add(p);
        }

        Changed?.Invoke();
    }

    private void Save() => _ = store.SetAsync(Key, items.Select(p => p.Id).ToList());

    public void Toggle(Product product)
    {
        var existing = items.FirstOrDefault(p => p.Id == product.Id);
        if (existing is null) items.Add(product);
        else items.Remove(existing);

        Save();
        Changed?.Invoke();
    }
}
