using FluentValidation;
using ParkingAPI.DTOs.User;
using ParkingAPI.Interfaces;

namespace ParkingAPI.Validators;

public class UserCreateValidator : AbstractValidator<UserCreateDto>
{
    private readonly IUserRepository _userRepository;

    public UserCreateValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
        
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required")
            .Length(3, 100).WithMessage("Username must be between 3 and 100 characters")
            .MustAsync(BeUniqueUsername).WithMessage("Username already exists");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MustAsync(BeUniqueEmail).WithMessage("Email already exists");
        
        RuleFor(x => x.MobileNo)
            .NotEmpty().WithMessage("Mobile number is required")
            .Matches(@"^[0-9]{10,15}$").WithMessage("Invalid mobile number format");
    }
    
    private async Task<bool> BeUniqueUsername(string username, CancellationToken cancellationToken)
    {
        return await _userRepository.IsUserNameUniqueAsync(username);
    }
    
    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return await _userRepository.IsEmailUniqueAsync(email);
    }
}

public class UserUpdateValidator : AbstractValidator<UserUpdateDto>
{
    private readonly IUserRepository _userRepository;

    public UserUpdateValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
        
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid ID is required");
        
        RuleFor(x => x.UserName)
            .Length(3, 100).When(x => !string.IsNullOrEmpty(x.UserName))
            .MustAsync(BeUniqueUsername).WithMessage("Username already exists");
        
        RuleFor(x => x.Password)
            .MinimumLength(6).When(x => !string.IsNullOrEmpty(x.Password))
            .WithMessage("Password must be at least 6 characters");
        
        RuleFor(x => x.Email)
            .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format")
            .MustAsync(BeUniqueEmail).WithMessage("Email already exists");
        
        RuleFor(x => x.MobileNo)
            .Matches(@"^[0-9]{10,15}$").When(x => !string.IsNullOrEmpty(x.MobileNo))
            .WithMessage("Invalid mobile number format");
    }
    
    private async Task<bool> BeUniqueUsername(string username, CancellationToken cancellationToken)
    {
        return await _userRepository.IsUserNameUniqueAsync(username);
    }
    
    private async Task<bool> BeUniqueEmail(string email, CancellationToken cancellationToken)
    {
        return await _userRepository.IsEmailUniqueAsync(email);
    }
}