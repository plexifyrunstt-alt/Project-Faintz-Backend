namespace ProjectFaintzBackend.DTOs
{
    public class BanAccountRequest
    {
        public string RequesterDiscordId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}