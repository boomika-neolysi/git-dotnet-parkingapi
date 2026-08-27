// ParkingAPI/Validators/HoldingValidator.cs
using FluentValidation;
using ParkingAPI.DTOs.Holding;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Validators;

public class HoldingCreateValidator : AbstractValidator<HoldingCreateDto>
{
    private readonly IGenericRepository<Models.Holding> _holdingRepository;

    public HoldingCreateValidator(IGenericRepository<Models.Holding> holdingRepository)
    {
        _holdingRepository = holdingRepository;
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Holding name is required")
            .MaximumLength(200).WithMessage("Holding name cannot exceed 200 characters")
            .MustAsync(BeUniqueName).WithMessage("Holding name already exists");
        
        RuleFor(x => x.Mobile)
            .Matches(@"^[0-9]{10,15}$").When(x => !string.IsNullOrEmpty(x.Mobile))
            .WithMessage("Invalid mobile number format");
        
        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
    
    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        var existing = await _holdingRepository.FindAsync(h => h.Name == name);
        return !existing.Any();
    }
}

public class HoldingUpdateValidator : AbstractValidator<HoldingUpdateDto>
{
    private readonly IGenericRepository<Models.Holding> _holdingRepository;

    public HoldingUpdateValidator(IGenericRepository<Models.Holding> holdingRepository)
    {
        _holdingRepository = holdingRepository;
        
        RuleFor(x => x.Id).GreaterThan(0);
        
        RuleFor(x => x.Name)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Name))
            .MustAsync(BeUniqueName).WithMessage("Holding name already exists");
    }
    
    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        var existing = await _holdingRepository.FindAsync(h => h.Name == name);
        return !existing.Any();
    }
}