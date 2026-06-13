namespace GazaReliefHub.Application.DTOs.Auth
{
    public class LoginDto
    {
        public string NationalId { get; set; } = string.Empty; // رقم هوية الموظف
        public string Password { get; set; } = string.Empty;   // كلمة السر
    }
}