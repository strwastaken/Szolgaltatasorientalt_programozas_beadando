namespace TechShopWinform;

internal class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string Brand { get; set; } = "";
    public int Price { get; set; }
    public string Currency { get; set; } = "HUF";
    public int Stock { get; set; }
    public double Rating { get; set; }
    public string CreatedAt { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}

internal class TopProduct : Product
{
    public int Sold { get; set; }
}
