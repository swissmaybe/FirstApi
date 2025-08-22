namespace Daniel.FirstApi;

public class Sale
{
    public Guid SaleId { get; set; }
    public Guid CarId { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal SalePrice { get; set; }
}