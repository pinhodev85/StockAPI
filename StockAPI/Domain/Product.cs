namespace StockAPI.Domain;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string? ProductDescription { get; set; }
    public double Price { get; set; }
    public int QuantityStock { get; set; }
    public DateTime RegistrationDate { get; set; }

    public Category Category { get; set; }
}
