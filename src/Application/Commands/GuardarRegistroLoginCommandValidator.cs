using FluentValidation;

namespace ICCorp.Login.Application.Commands;

/// <summary>
/// Validator for GuardarRegistroLoginCommand
/// </summary>
public class GuardarRegistroLoginCommandValidator : AbstractValidator<GuardarRegistroLoginCommand>
{
    public GuardarRegistroLoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email format is invalid")
            .MaximumLength(255).WithMessage("Email must not exceed 255 characters");

        RuleFor(x => x.IdAplicacion)
            .NotEmpty().WithMessage("Application ID is required")
            .MaximumLength(100).WithMessage("Application ID must not exceed 100 characters");

        RuleFor(x => x.Ip)
            .NotEmpty().WithMessage("IP address is required")
            .MaximumLength(45).WithMessage("IP address must not exceed 45 characters"); // IPv6 max length

        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("Date is required")
            .LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5))
            .WithMessage("Date cannot be in the future");

        RuleFor(x => x.Glosa)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
    }
}



