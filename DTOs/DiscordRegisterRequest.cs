namespace Project_Faintz_Backend.DTOs
{
    public class DiscordRegisterRequest
    {
        public string DiscordId { get; set; } = string.Empty;
        public string DiscordUsername { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}