using FluentValidation;
using BookingSystem.Communication.Requests;

namespace BookingSystem.API.UseCase.Validation;

public class LoginUserRequestValidator : AbstractValidator<LoginUserRequest>
{
    public LoginUserRequestValidator ()
    {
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