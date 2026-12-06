namespace OnlineShopping.Static.Models;

public class CartItem
{
    public Product Product { get; set; } = default!;
    public int Quantity { get; set; } = 1;
    public bool Selected { get; set; } = true;
    public string? Size { get; set; }
    public string? Color { get; set; }
}
