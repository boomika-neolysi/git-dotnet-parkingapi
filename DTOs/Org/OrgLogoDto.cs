using Microsoft.AspNetCore.Http;

namespace ParkingAPI.DTOs.Org;

public class OrgLogoDto
{
    public int Id { get; set; }
    public IFormFile? LogoFile { get; set; }
    public string? LogoUrl { get; set; }
}

public class OrgLogoResponseDto
{
    public int Id { get; set; }
    public string? LogoUrl { get; set; }
    public string? FileName { get; set; }
    public long FileSize { get; set; }
}