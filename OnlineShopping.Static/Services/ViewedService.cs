using OnlineShopping.Static.Models;

namespace OnlineShopping.Static.Services;

public class ViewedService
{
    private const string Key = "viewed";

    private readonly List<Product> items = new();
    private readonly LocalStore store;
    private readonly CatalogService catalog;

    public ViewedService(LocalStore store, CatalogService catalog)
    {
        this.store = store;
        this.catalog = catalog;
    }

    public IReadOnlyList<Product> Items => items;

    public event Action? Changed;

    public async Task InitAsync()
    {
        var ids = await store.GetAsync<List<int>>(Key);
        if (ids is null) return;

        foreach (var id in ids.Take(20))
        {
            var p = catalog.GetById(id);
            if (p is not null) items.Add(p);
        }

        Changed?.Invoke();
    }

    public void Add(Product product)
    {
        items.RemoveAll(p => p.Id == product.Id);
        items.Insert(0, product);
        if (items.Count > 20) items.RemoveAt(items.Count - 1);

        _ = store.SetAsync(Key, items.Select(p => p.Id).ToList());
        Changed?.Invoke();
    }
}
