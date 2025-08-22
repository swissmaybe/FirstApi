namespace Daniel.FirstApi;

public class ServiceRecord
{
    public Guid ServiceRecordId { get; set; }
    public Guid CarId { get; set; }
    public Guid ServiceCenterId { get; set; }
    public DateTime ServiceDate { get; set; }
    public string Description { get; set; }
}