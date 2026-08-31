namespace Api.NeededDto.Identity
{
    public class UpdateProfileDto
    {

        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public IFormFile? Photo { get; set; }
        public bool? DeletePhoto { get; set; }
    }
}
