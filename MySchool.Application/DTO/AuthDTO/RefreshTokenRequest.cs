namespace MySchool.Application.DTO.AuthDTO
{
    public class RefreshTokenRequest
    {
        public string Token { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
    }
}
