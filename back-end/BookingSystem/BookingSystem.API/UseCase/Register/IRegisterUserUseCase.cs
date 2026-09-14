using BookingSystem.Communication.Requests;
using BookingSystem.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.UseCase.Register;

public interface IRegisterUserUseCase
{
    Task<AuthResponse> RegisterUserAsync(RegisterUserRequest request);
}