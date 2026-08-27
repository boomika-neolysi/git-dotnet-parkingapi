namespace ParkingAPI.DTOs.VehicleMaster;

public class VehicleMasterListDto
{
    public int Id { get; set; }
    public string? VehicleNo { get; set; }
    public string? VehicleDesc { get; set; }
    public string? VehicleTypeName { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
}