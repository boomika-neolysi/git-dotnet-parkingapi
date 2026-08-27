using FluentValidation;
using ParkingAPI.DTOs.Org;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Validators;

public class OrgCreateValidator : AbstractValidator<OrgCreateDto>
{
    private readonly IOrgRepository _orgRepository;

    public OrgCreateValidator(IOrgRepository orgRepository)
    {
        _orgRepository = orgRepository;
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Organization name is required")
            .MaximumLength(200).WithMessage("Organization name cannot exceed 200 characters")
            .MustAsync(BeUniqueName).WithMessage("Organization name already exists");
        
        RuleFor(x => x.Mobile)
            .Matches(@"^[0-9]{10,15}$").When(x => !string.IsNullOrEmpty(x.Mobile))
            .WithMessage("Invalid mobile number format");
        
        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
    
    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return await _orgRepository.IsNameUniqueAsync(name);
    }
}

public class OrgUpdateValidator : AbstractValidator<OrgUpdateDto>
{
    private readonly IOrgRepository _orgRepository;

    public OrgUpdateValidator(IOrgRepository orgRepository)
    {
        _orgRepository = orgRepository;
        
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid ID is required");
        
        RuleFor(x => x.Name)
            .MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Name))
            .MustAsync(BeUniqueName).WithMessage("Organization name already exists");
        
        RuleFor(x => x.Mobile)
            .Matches(@"^[0-9]{10,15}$").When(x => !string.IsNullOrEmpty(x.Mobile))
            .WithMessage("Invalid mobile number format");
        
        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
    
    private async Task<bool> BeUniqueName(string name, CancellationToken cancellationToken)
    {
        return await _orgRepository.IsNameUniqueAsync(name);
    }
}