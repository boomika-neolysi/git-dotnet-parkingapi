using FluentValidation;
using ParkingAPI.DTOs.Ticket;

namespace ParkingAPI.Validators;

public class EntryTicketValidator : AbstractValidator<EntryTicketRequestDto>
{
    public EntryTicketValidator()
    {
        RuleFor(x => x.VehicleNo)
            .NotEmpty().WithMessage("Vehicle number is required")
            .MaximumLength(50).WithMessage("Vehicle number cannot exceed 50 characters");
        
        RuleFor(x => x.VehicleTypeId)
            .GreaterThan(0).WithMessage("Valid vehicle type is required");
        
        RuleFor(x => x.ParkingZoneId)
            .GreaterThan(0).WithMessage("Parking zone is required");
        
        RuleFor(x => x.DriverPhoneNo1)
            .Matches(@"^[0-9]{10}$").When(x => !string.IsNullOrEmpty(x.DriverPhoneNo1))
            .WithMessage("Phone number must be 10 digits");
        
        RuleFor(x => x.PrepaidAmount)
            .GreaterThan(0).When(x => x.IsPrepaid)
            .WithMessage("Prepaid amount must be greater than 0");
        
        RuleFor(x => x.PrepaidModeOfBillId)
            .NotNull().When(x => x.IsPrepaid)
            .WithMessage("Payment mode is required for prepaid tickets");
    }
}

public class ExitTicketValidator : AbstractValidator<ExitTicketRequestDto>
{
    public ExitTicketValidator()
    {
        RuleFor(x => x.TicketId)
            .GreaterThan(0).WithMessage("Valid ticket ID is required");
        
        RuleFor(x => x.ExitDeviceId)
            .GreaterThan(0).WithMessage("Exit device ID is required");
        
        RuleFor(x => x.ExitUserId)
            .GreaterThan(0).WithMessage("Exit user ID is required");
        
        RuleFor(x => x.CalculatedFee)
            .GreaterThanOrEqualTo(0).When(x => x.CalculatedFee.HasValue)
            .WithMessage("Calculated fee cannot be negative");
    }
}