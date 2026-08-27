using FluentValidation;
using ParkingAPI.DTOs.PaymentAdjustment;

namespace ParkingAPI.Validators;

public class PaymentAdjustmentCreateValidator : AbstractValidator<PaymentAdjustmentCreateDto>
{
    public PaymentAdjustmentCreateValidator()
    {
        RuleFor(x => x.AdjustedAmount)
            .GreaterThanOrEqualTo(0).When(x => x.AdjustedAmount.HasValue)
            .WithMessage("Adjusted amount cannot be negative");
        
        RuleFor(x => x.PurchasedAmount)
            .GreaterThanOrEqualTo(0).When(x => x.PurchasedAmount.HasValue)
            .WithMessage("Purchased amount cannot be negative");
        
        RuleFor(x => x.PurchaseRefNo)
            .MaximumLength(200).WithMessage("Purchase reference number cannot exceed 200 characters");
    }
}