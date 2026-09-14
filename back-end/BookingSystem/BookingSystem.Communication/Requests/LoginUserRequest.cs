namespace BookingSystem.Communication.Requests;

public class LoginUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public LoginUserRequest(string email, string phoneNumber)
    {
        Email = email;
        PhoneNumber = phoneNumber;
    }
}