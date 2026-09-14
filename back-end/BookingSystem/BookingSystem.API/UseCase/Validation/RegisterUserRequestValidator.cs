using BookingSystem.Communication.Requests;
using FluentValidation;

namespace BookingSystem.API.UseCase.Validation;

public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(user => user.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(4).WithMessage("Username must be at least 4 characters long.")
            .MaximumLength(26).WithMessage("Username must not exceed 26 characters.");
        RuleFor(user => user.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email is invalid.");
        RuleFor(user => user.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            //Formato Internacional E.164 (+5511999998888) - Recomendado para APIs
            .Matches(@"^\+[1-9]\d{1,14}$")
            .WithMessage("O telefone deve estar no formato internacional E.164 (ex: +5511999998888).");
    }
}