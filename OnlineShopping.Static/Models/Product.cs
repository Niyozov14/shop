namespace OnlineShopping.Static.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsNew { get; set; }
    public int CategoryId { get; set; }
    public string? Sizes { get; set; }
    public string? Colors { get; set; }

    public int DiscountPercent =>
        OldPrice is > 0 && OldPrice > Price
            ? (int)Math.Round((1 - Price / OldPrice.Value) * 100)
            : 0;
}
