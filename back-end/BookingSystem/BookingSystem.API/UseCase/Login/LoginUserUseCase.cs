using BookingSystem.API.Entities;
using BookingSystem.API.Services;
using Microsoft.AspNetCore.Identity;
using BookingSystem.API.UseCase.Validation;
using BookingSystem.Communication.Requests;
using BookingSystem.Communication.Responses;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.API.UseCase.Login;

public class LoginUserUseCase : ILoginUserUseCase
{
    private readonly UserManager<ApplicationUser> _userManager;
    public readonly TokenService _tokenService;

    public LoginUserUseCase(UserManager<ApplicationUser> userManager, TokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }
    
    public async Task<AuthResponse> LoginUserAsync(LoginUserRequest request)
    {
        Validate(request);
        
        var  user = await _userManager.FindByEmailAsync(request.Email) ?? await _userManager
            .Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);
        
        if (user == null) throw new Exception("User not found");

        var token = await  _tokenService.CreateTokenAsync(user);
        return new AuthResponse(token);
    }
    
    private void Validate(LoginUserRequest request)
    {
        var validator = new LoginUserRequestValidator();
        
        var validationResults = validator.Validate(request);

        if (!validationResults.IsValid)
        {
            // var errors = validationResults.Errors.Select(x => x.ErrorMessage);
            throw new Exception();
        }
    }
}