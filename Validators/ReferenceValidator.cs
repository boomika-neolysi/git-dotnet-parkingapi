using FluentValidation;
using ParkingAPI.DTOs.Reference;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Validators;

public class ReferenceCreateValidator : AbstractValidator<ReferenceCreateDto>
{
    private readonly IGenericRepository<Models.Reference> _referenceRepository;

    public ReferenceCreateValidator(IGenericRepository<Models.Reference> referenceRepository)
    {
        _referenceRepository = referenceRepository;
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Reference name is required")
            .MaximumLength(200).WithMessage("Reference name cannot exceed 200 characters")
            .MustAsync(BeUniqueName).WithMessage("Reference name already exists");
    }
    
    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return !await _referenceRepository.ExistsAsync(r => r.Name == name);
    }
}