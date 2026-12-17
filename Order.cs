namespace StoreApp;

public class Order
{
    public string Id { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public Address ShippingAddress { get; set; } = new();   // one owned object
    public List<OrderLine> Lines { get; set; } = [];        // an owned collection
}

public class Address
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
}

public class OrderLine
{
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
}
