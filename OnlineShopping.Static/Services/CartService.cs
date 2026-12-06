using OnlineShopping.Static.Models;

namespace OnlineShopping.Static.Services;

public class StoredCartItem
{
    public int ProductId { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }
    public int Quantity { get; set; } = 1;
    public bool Selected { get; set; } = true;
}

public class CartService
{
    private const string Key = "cart";

    private readonly List<CartItem> items = new();
    private readonly LocalStore store;
    private readonly CatalogService catalog;

    public CartService(LocalStore store, CatalogService catalog)
    {
        this.store = store;
        this.catalog = catalog;
    }

    public IReadOnlyList<CartItem> Items => items;
    public int Count => items.Sum(i => i.Quantity);
    public decimal Total => items.Where(i => i.Selected).Sum(i => i.Product.Price * i.Quantity);

    public event Action? Changed;

    public async Task InitAsync()
    {
        var saved = await store.GetAsync<List<StoredCartItem>>(Key);
        if (saved is null) return;

        foreach (var s in saved)
        {
            var p = catalog.GetById(s.ProductId);
            if (p is null) continue;

            items.Add(new CartItem
            {
                Product = p,
                Size = s.Size,
                Color = s.Color,
                Quantity = Math.Max(1, s.Quantity),
                Selected = s.Selected
            });
        }

        Changed?.Invoke();
    }

    private void Save() => _ = store.SetAsync(Key, items.Select(i => new StoredCartItem
    {
        ProductId = i.Product.Id,
        Size = i.Size,
        Color = i.Color,
        Quantity = i.Quantity,
        Selected = i.Selected
    }).ToList());

    public void Add(Product product, string? size = null, string? color = null)
    {
        var existing = items.FirstOrDefault(i =>
            i.Product.Id == product.Id && i.Size == size && i.Color == color);

        if (existing is null)
            items.Add(new CartItem { Product = product, Size = size, Color = color });
        else
            existing.Quantity++;

        Save();
        Changed?.Invoke();
    }

    public void ChangeQuantity(CartItem item, int delta)
    {
        item.Quantity = Math.Max(1, item.Quantity + delta);
        Save();
        Changed?.Invoke();
    }

    public void Remove(CartItem item)
    {
        items.Remove(item);
        Save();
        Changed?.Invoke();
    }

    public void SetAllSelected(bool selected)
    {
        foreach (var i in items) i.Selected = selected;
        Save();
        Changed?.Invoke();
    }

    public void Notify()
    {
        Save();
        Changed?.Invoke();
    }
}
