using MySchool.Application.DTO.AuthDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IAccountService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task LogoutAsync(string userId);
        Task<AuthResponse> RefreshTokenAsync(string token, string deviceId, string deviceName, string ipAddress, string userAgent);
        Task ChangePasswordAsync(string userId, string currentPassword, string newPassword);
    }
}
