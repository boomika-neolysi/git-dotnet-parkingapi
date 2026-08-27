using FluentValidation;
using ParkingAPI.DTOs.Refund;

namespace ParkingAPI.Validators;

public class RefundCreateValidator : AbstractValidator<RefundCreateDto>
{
    public RefundCreateValidator()
    {
        RuleFor(x => x.AmountPaid)
            .GreaterThanOrEqualTo(0).When(x => x.AmountPaid.HasValue)
            .WithMessage("Amount paid cannot be negative");
        
        RuleFor(x => x.Purpose)
            .MaximumLength(500).WithMessage("Purpose cannot exceed 500 characters");
        
        RuleFor(x => x.Mode)
            .MaximumLength(50).WithMessage("Mode cannot exceed 50 characters");
        
        RuleFor(x => x.Time)
            .LessThanOrEqualTo(DateTime.UtcNow).When(x => x.Time.HasValue)
            .WithMessage("Refund time cannot be in the future");
    }
}