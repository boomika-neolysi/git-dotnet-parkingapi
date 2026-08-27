// ==================================================
// ParkingAPI/DTOs/VehicleMaster/VehicleMasterResponseDto.cs
// ==================================================
using System;

namespace ParkingAPI.DTOs.VehicleMaster;

public class VehicleMasterResponseDto
{
    public int Id { get; set; }
    public string? VehicleNo { get; set; }
    public string? VehicleDesc { get; set; }
    public int? RefRlvehicleTypeId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects - NO audit users
    public VehicleMasterVehicleTypeDto? VehicleType { get; set; }
}

public class VehicleMasterVehicleTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}