namespace StoreApp;

public class Product
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<Review> Reviews { get; set; } = [];         // one-to-many
    public List<Category> Categories { get; set; } = [];    // many-to-many
}

public class Review
{
    public string Id { get; set; } = "";
    public int Rating { get; set; }
    public string Comment { get; set; } = "";

    public string ProductId { get; set; } = "";
    public Product Product { get; set; } = null!;

    public string ReviewerId { get; set; } = "";
    public Customer Reviewer { get; set; } = null!;
}

public class Customer
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}

public class Category
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = [];
}
