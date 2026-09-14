namespace BookingSystem.Communication.Requests;

public class RegisterUserRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; }  = string.Empty;
    
    public RegisterUserRequest(string username, string email, string phoneNumber)
    {
        UserName = username;
        Email = email;
        PhoneNumber = phoneNumber;
    }
}