using BookingSystem.API.Entities;
using BookingSystem.API.UseCase.Register;
using BookingSystem.Communication.Requests;
using BookingSystem.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UserController : Controller
{ 
    private readonly IRegisterUserUseCase _registerUserUseCase;

    public UserController(IRegisterUserUseCase registerUserUseCase)
    {
        _registerUserUseCase = registerUserUseCase;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterUserRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.UserName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };
        
        var response = await _registerUserUseCase.RegisterUserAsync(request);
        
        return Created(string.Empty, response);
    }
        
        
    
}