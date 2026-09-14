using BookingSystem.Communication.Responses;
using BookingSystem.Communication.Requests;

namespace BookingSystem.API.UseCase.Login;

public interface ILoginUserUseCase
{
    Task<AuthResponse> LoginUserAsync(LoginUserRequest request);
    
}