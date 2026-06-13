using FluentValidation;
using UnitConversion.API.Models;

public class ConversionRequestValidator
    : AbstractValidator<ConversionRequestDto>
{
    public ConversionRequestValidator()
    {
        RuleFor(x => x.Category)
            .NotEmpty();

        RuleFor(x => x.FromUnit)
            .NotEmpty();

        RuleFor(x => x.ToUnit)
            .NotEmpty();
    }
}