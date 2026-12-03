namespace ConnectApp.Repositories.Auths.Token
{
    public class JwtSettings
    {
        public Guid SectionId { get; set; }
        public string Secret { get; set; } = string.Empty;
        public int ExpiryInHours { get; set; } = 2;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = "ConnectAppClient";
        public string Salt { get; set; } = string.Empty;
        public int RefreshTokenExpiryInDays { get; set; } = 1;
        public int Iterations { get; set; } = 10000;
        public int KeySize { get; set; } = 32;

    }
}
