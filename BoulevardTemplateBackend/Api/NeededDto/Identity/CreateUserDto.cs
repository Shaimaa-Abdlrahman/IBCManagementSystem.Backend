using Application.Common.Models.Assets;
using Application.Common.Models.Enums;

namespace Api.NeededDto.Identity
{
    public class CreateUserDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string FullName { get; set; } = null!;
        public IFormFile? Photo { get; set; }
        public int JobRole { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();
        public List<Guid> NotificationGroupIds { get; set; } = new List<Guid>();
        public bool IsActive { get; set; } = true;
    }
}
