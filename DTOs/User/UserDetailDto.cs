namespace ParkingAPI.DTOs.User;

public class UserDetailDto : UserResponseDto
{
    public List<AuditEntryDto> CreatedRecords { get; set; } = new();
    public List<AuditEntryDto> ModifiedRecords { get; set; } = new();
}

public class AuditEntryDto
{
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? EntityName { get; set; }
    public DateTime Date { get; set; }
}