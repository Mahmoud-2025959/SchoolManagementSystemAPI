using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MySchool.Application.Contracts;
using MySchool.Application.Common.Models.Settings;
using MySchool.Domain.Entities;
using MySchool.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class TokenService :ITokenService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOptions<JwtOptions> _jwtSettings;
        private readonly IApplicationDbContext _context;

        public TokenService(UserManager<ApplicationUser> userManager, IOptions<JwtOptions> jwtOptions, IApplicationDbContext context)
        {
            _userManager = userManager;
            _jwtSettings = jwtOptions;
            _context = context;
        }

        public async Task<string> GenerateAccessTokenAsync(ApplicationUser user)
        {
            var Roles = await _userManager.GetRolesAsync(user);
            var Claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty)
            };
            Claims.AddRange(Roles.Select(r => new Claim(ClaimTypes.Role, r)));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Value.SigningKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Value.Issuer,
                audience: _jwtSettings.Value.Audience,
                claims: Claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.Value.DurationInMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);


        }
        public async Task<RefreshToken> GenerateRefreshTokenAsync(ApplicationUser user)
        {
            var token = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                UserId = user.Id,
                ExpiryDate = DateTime.UtcNow.AddMinutes(_jwtSettings.Value.DurationInMinutes),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true,
                IsRevoked = false
            };

            _context.RefreshTokens.Add(token);
            await _context.SaveChangesAsync();

            return token;
        }

        public async Task InvalidateRefreshTokenAsync(string token)
        {
            var existing = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token);
            if (existing != null)
            {
                existing.IsRevoked = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<RefreshToken?> GetValidRefreshTokenAsync(string token)
        {
            var existing = await _context.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsRevoked);

            if (existing == null || existing.ExpiryDate < DateTime.UtcNow)
                return null;

            return existing;
        }
    }
}

