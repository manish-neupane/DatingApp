namespace Api.DTOs
{
    public class MvUser
    {
        public required string Id { get; set; }
        public required  string DisplayName { get; set; }
        public required string Email { get; set; }
        public string? ImageUrl { get; set; }
        public required string Token { get; set; }
    }
}
