namespace Api.NeededDto.Identity
{
    public class UpdateUserByAdminDto
    {
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public IFormFile? Photo { get; set; }
        public bool? DeletePhoto { get; set; }
        public int JobRole { get; set; }
        public bool IsActive { get; set; }
        public List<string> GroupIds { get; set; } = new List<string>();
        public List<Guid> NotificationGroupIds { get; set; } = new List<Guid>();

    }
}
