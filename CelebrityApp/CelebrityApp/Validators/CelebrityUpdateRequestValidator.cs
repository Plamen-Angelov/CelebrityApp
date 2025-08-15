using CelebrityApp.Models;
using FluentValidation;
using System.Globalization;

using static CelebrityApp.Common.Constants.ValidationConstants;

namespace CelebrityApp.Validators;

public class CelebrityUpdateRequestValidator : AbstractValidator<CelebrityUpdateRequest>
{
    private static readonly string[] genders = ["male", "female", "unknown"];

    public CelebrityUpdateRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(Celebrity_Name_Required)
            .MinimumLength(2)
            .WithMessage(Celebrity_Name_Min_Length);

        RuleFor(x => x.BirthDate)
            .NotEmpty()
            .WithMessage(Birth_Date_Required)
            .Must(BeAValidDate)
            .WithMessage(Birth_Date_Invalid)
            .Must(BeInValidRange)
            .WithMessage(string.Format(Birth_Date_Must_Be_In_Range, new DateTime(1850, 01, 01), DateTime.Now));

        RuleFor(x => x.Gender)
           .NotEmpty()
           .WithMessage(Gender_Required)
           .Must(gender => genders.Contains(gender))
           .WithMessage(Gender_Invalid);

        RuleFor(x => x.Role)
            .NotEmpty()
            .WithMessage("Role is required.")
            .MinimumLength(3)
            .WithMessage(Role_Min_Lenght);

        RuleFor(x => x.ImageUrl)
            .NotEmpty()
            .WithMessage(Image_Required);
    }

    private bool BeAValidDate(string dateString)
    {
        return DateTime.TryParseExact(dateString, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    private bool BeInValidRange(string dateString)
    {
        if (!DateTime.TryParseExact(dateString, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return false;
        }

        var minDate = new DateTime(1850, 1, 1);
        var maxDate = DateTime.Now;

        return date >= minDate && date <= maxDate;
    }
}
