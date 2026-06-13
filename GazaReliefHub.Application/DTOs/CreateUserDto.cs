using GazaReliefHub.Domain.Enums;

namespace GazaReliefHub.Application.DTOs.Auth
{
    public class CreateUserDto
    {
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }
}