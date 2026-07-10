using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface ITokenService
    {
        Task<string> GenerateAccessTokenAsync(ApplicationUser user);
        Task<RefreshToken> GenerateRefreshTokenAsync(ApplicationUser user);
        Task InvalidateRefreshTokenAsync(string token);
        Task<RefreshToken?> GetValidRefreshTokenAsync(string token);
    }
}
