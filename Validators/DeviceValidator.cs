using FluentValidation;
using ParkingAPI.DTOs.Device;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Validators;

public class DeviceCreateValidator : AbstractValidator<DeviceCreateDto>
{
    private readonly IGenericRepository<Models.Device> _deviceRepository;

    public DeviceCreateValidator(IGenericRepository<Models.Device> deviceRepository)
    {
        _deviceRepository = deviceRepository;
        
        RuleFor(x => x.DeviceNo)
            .MaximumLength(100).WithMessage("Device number cannot exceed 100 characters")
            .MustAsync(BeUniqueDeviceNo).WithMessage("Device number already exists");
        
        RuleFor(x => x.IpAddress)
            .Matches(@"^(\d{1,3}\.){3}\d{1,3}$").When(x => !string.IsNullOrEmpty(x.IpAddress))
            .WithMessage("Invalid IP address format");
    }
    
    private async Task<bool> BeUniqueDeviceNo(string deviceNo, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceNo)) return true;
        return !await _deviceRepository.ExistsAsync(d => d.DeviceNo == deviceNo);
    }
}