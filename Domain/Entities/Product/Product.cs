namespace Domain.Entities.Product;

public class Product
{
    private Product(string name, Money price)
    {
        Name = name;
        Price = price;
    }
    private Product()
    {
    }

    public Guid Id { get; private set; }
    public string? Name { get; private set; } = string.Empty;
    public Money? Price { get; private set; }
    public Sku? Sku { get; private set; } 

}