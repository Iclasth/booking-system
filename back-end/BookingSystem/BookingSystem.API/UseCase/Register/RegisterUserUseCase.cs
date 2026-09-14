using BookingSystem.API.Entities;
using BookingSystem.API.Services;
using BookingSystem.API.UseCase.Validation;
using BookingSystem.Communication.Requests;
using BookingSystem.Communication.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.UseCase.Register;

public class RegisterUserUseCase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly TokenService _tokenService;

    public RegisterUserUseCase(UserManager<ApplicationUser> userManager,  TokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegisterUserAsync(RegisterUserRequest request)
    {
        Validate(request);
        
        var userExists = await _userManager.FindByEmailAsync(request.Email);
        
        if (userExists != null)
        {
            throw new Exception("User already exists.");
        }

        var user = new ApplicationUser()
        {
            UserName = request.UserName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user);
        
        var token = _tokenService.CreateToken(user);
        return new AuthResponse(token);
    }

    private void Validate(RegisterUserRequest request)
    {
        var validator = new RegisterUserRequestValidator();
        
        var validationResults = validator.Validate(request);

        if (!validationResults.IsValid)
        {
            // var errors = validationResults.Errors.Select(x => x.ErrorMessage);
            throw new Exception();
        }
    }
}