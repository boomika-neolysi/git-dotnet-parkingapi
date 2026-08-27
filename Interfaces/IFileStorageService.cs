using Microsoft.AspNetCore.Http;

namespace ParkingAPI.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(IFormFile file, string subDirectory = "logos");
    Task<bool> DeleteFileAsync(string filePath);
    string GetFileUrl(string filePath);
    bool IsValidImage(IFormFile file);
    Task<(byte[] bytes, string contentType)> GetFileBytesAsync(string filePath);
}