namespace MySchool.Application.Common.Models.Settings
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; } = 60;
        public string SigningKey { get; set; } = string.Empty;
    }
}
