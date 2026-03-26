namespace ProjectFaintzBackend.DTOs
{
    public class BanAccountResponse
    {
        public string Username { get; set; } = string.Empty;
        public bool IsBanned { get; set; }
    }
}