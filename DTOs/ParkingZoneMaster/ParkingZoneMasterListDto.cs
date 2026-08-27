namespace ParkingAPI.DTOs.ParkingZoneMaster;

public class ParkingZoneMasterListDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? LocationAddress { get; set; }
    public string? PaymentTypeName { get; set; }
    public string? TariffTypeName { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}