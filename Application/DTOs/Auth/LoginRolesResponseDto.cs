using Domain.Enums;

namespace Application.DTOs.Auth
{
    public class LoginRolesResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public SystemRole code { get; set; }
    }
}
