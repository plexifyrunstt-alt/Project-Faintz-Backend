namespace ProjectFaintzBot.DTOs
{
    public class DiscordAccountDetailsResponse
    {
        public int Id { get; set; }
        public string DiscordId { get; set; } = string.Empty;
        public string DiscordUsername { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsBanned { get; set; }
        public string CreatedAt { get; set; } = string.Empty;
    }
}