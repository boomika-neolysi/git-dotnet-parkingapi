namespace ParkingAPI.DTOs.ParkingZoneMaster;

public class ParkingZoneMasterResponseDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public ParkingZoneMasterLocationDto? Location { get; set; }
    public ParkingZoneMasterPaymentTypeDto? PaymentType { get; set; }
    public ParkingZoneMasterTariffTypeDto? TariffType { get; set; }
    public ParkingZoneMasterUserDto? CreatedByUser { get; set; }
    public ParkingZoneMasterUserDto? ModifiedByUser { get; set; }
}

public class ParkingZoneMasterLocationDto
{
    public int Id { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public bool IsActive { get; set; }
}

public class ParkingZoneMasterPaymentTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ParkingZoneMasterTariffTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ParkingZoneMasterUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}