using FluentValidation;
using ParkingAPI.DTOs.Tariff;

namespace ParkingAPI.Validators;

public class TariffCreateValidator : AbstractValidator<TariffCreateDto>
{
    public TariffCreateValidator()
    {
        RuleFor(x => x.FromHour)
            .InclusiveBetween(0, 23).WithMessage("FromHour must be between 0 and 23");
        
        RuleFor(x => x.ToHour)
            .InclusiveBetween(1, 24).WithMessage("ToHour must be between 1 and 24")
            .GreaterThan(x => x.FromHour).WithMessage("ToHour must be greater than FromHour");
        
        RuleFor(x => x.Rate)
            .GreaterThan(0).WithMessage("Rate must be greater than 0");
        
        RuleFor(x => x.DayOfWeek)
            .Must(BeValidDayOfWeek).When(x => !string.IsNullOrEmpty(x.DayOfWeek))
            .WithMessage("DayOfWeek must be a valid day (Monday, Tuesday, etc.)");
    }
    
    // FIXED: Changed parameter type to string (non-nullable) and added null check
    private bool BeValidDayOfWeek(string? day)
    {
        if (string.IsNullOrEmpty(day)) return true;
        var validDays = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        return validDays.Contains(day, StringComparer.OrdinalIgnoreCase);
    }
}