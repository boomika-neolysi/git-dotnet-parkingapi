namespace ParkingAPI.DTOs.Ticket;

public class TicketResponseDto
{
    public int Id { get; set; }
    public DateTime? InTime { get; set; }
    public DateTime? OutTime { get; set; }
    public bool IsAdjusted { get; set; }
    public decimal? FeeAmount { get; set; }
    public bool IsExempted { get; set; }
    public string? Description { get; set; }
    public string? TicketNo { get; set; }
    public int? PrintCount { get; set; }
    public string? Status { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    
    // Nested foreign key objects
    public TicketVehicleMasterDto? VehicleMaster { get; set; }
    public TicketParkingZoneDto? ParkingZoneMaster { get; set; }
    public TicketTariffDto? Tariff { get; set; }
    public TicketDriverDto? DriverMaster { get; set; }
    public TicketModeOfBillDto? ModeOfBill { get; set; }
    public TicketExemptedTypeDto? ExemptedType { get; set; }
    public TicketOrgDto? Org { get; set; }
    public TicketHoldingDto? Holding { get; set; }
    public TicketUserDto? CreatedByUser { get; set; }
    public TicketUserDto? ModifiedByUser { get; set; }
    
    // Collections
    public List<TicketPaymentDto> Payments { get; set; } = new();
    public List<TicketPaymentAdjustmentDto> PaymentAdjustments { get; set; } = new();
    public List<TicketRefundDto> Refunds { get; set; } = new();
}

public class TicketVehicleMasterDto
{
    public int Id { get; set; }
    public string? VehicleNo { get; set; }
    public string? VehicleDesc { get; set; }
}

public class TicketParkingZoneDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}

public class TicketTariffDto
{
    public int Id { get; set; }
    public int FromHour { get; set; }
    public int ToHour { get; set; }
    public decimal Rate { get; set; }
}

public class TicketDriverDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string PhoneNo1 { get; set; } = string.Empty;
}

public class TicketModeOfBillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TicketExemptedTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TicketOrgDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TicketHoldingDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class TicketUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class TicketPaymentDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string? TransactionRef { get; set; }
    public string? Status { get; set; }
}

public class TicketPaymentAdjustmentDto
{
    public int Id { get; set; }
    public decimal? AdjustedAmount { get; set; }
    public string? PurchaseRefNo { get; set; }
}

public class TicketRefundDto
{
    public int Id { get; set; }
    public decimal? AmountPaid { get; set; }
    public DateTime? Time { get; set; }
    public string? Purpose { get; set; }
}