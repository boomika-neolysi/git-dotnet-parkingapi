// ==================================================
// DTOs/Reference/ReferenceSearchDtos.cs 
// ==================================================
namespace ParkingAPI.DTOs.Reference;

public class ReferenceHierarchyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<ReferenceListItemDto> Items { get; set; } = new();
}

public class ReferenceListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

public class ReferenceSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ReferenceListCount { get; set; }
    public bool IsActive { get; set; }
}