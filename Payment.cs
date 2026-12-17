namespace StoreApp;

public class Payment
{
    public string Id { get; set; } = "";
    public string OrderId { get; set; } = "";
    public int AmountInCents { get; set; }
}
