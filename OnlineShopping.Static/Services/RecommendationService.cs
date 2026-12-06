using OnlineShopping.Static.Models;

namespace OnlineShopping.Static.Services;

public class RecommendationService
{
    private readonly CatalogService catalog;
    private readonly CartService cart;
    private readonly FavoritesService favorites;
    private readonly ViewedService viewed;

    public RecommendationService(CatalogService catalog, CartService cart,
                                 FavoritesService favorites, ViewedService viewed)
    {
        this.catalog = catalog;
        this.cart = cart;
        this.favorites = favorites;
        this.viewed = viewed;
    }

    public List<Product> GetRecommended(int take = 10)
    {
        var score = new Dictionary<int, int>();

        void AddScore(int categoryId, int points) { if (categoryId == 0) return;
            score[categoryId] = score.GetValueOrDefault(categoryId) + points; }

        foreach (var p in viewed.Items) AddScore(p.CategoryId, 1);
        foreach (var p in favorites.Items) AddScore(p.CategoryId, 3);
        foreach (var i in cart.Items) AddScore(i.Product.CategoryId, 2);

        var inCart = cart.Items.Select(i => i.Product.Id).ToHashSet();

        return catalog.All
            .Where(p => !inCart.Contains(p.Id))
            .OrderByDescending(p => score.GetValueOrDefault(p.CategoryId))
            .ThenByDescending(p => p.DiscountPercent)
            .Take(take)
            .ToList();
    }
}
