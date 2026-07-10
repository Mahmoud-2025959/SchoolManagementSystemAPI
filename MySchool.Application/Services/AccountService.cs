using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using MySchool.Application.Contracts;
using MySchool.Application.DTO.AuthDTO;
using MySchool.Application.Models;
using MySchool.Domain.Entities;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager; 
        private readonly ITokenService _tokenService;
        private readonly AppDbContext _context;
        private readonly ILogger<AccountService> _logger;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager, 
            ITokenService tokenService,
            AppDbContext context,ILogger<AccountService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
            _context = context;
            _logger = logger;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            _logger.LogInformation("Starting registration for email: {Email}", request.Email);

            if (request.Password != request.ConfirmPassword)
                throw new ArgumentException("Passwords do not match");
       
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = $"{request.FirstName}{request.LastName}",
                Email = request.Email,
                firstname = request.FirstName,
                lastname = request.LastName,
                dateofbirth = request.DateOfBirth,
                address = request.Address,
                city = request.City,
                country = request.Country,
                PhoneNumber = request.PhoneNumber,
                Gender = request.Gender,
                NationalId = request.NationalId,
                Role = request.Role
                

            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                _logger.LogError("User registration failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                throw new ApplicationException(string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                _logger.LogInformation("Creating role: {Role}", request.Role);
                await _roleManager.CreateAsync(new ApplicationRole {Name= request.Role });
            }

                await _userManager.AddToRoleAsync(user, request.Role);
                _logger.LogInformation("User registered successfully: {Email}", request.Email);
                return await LoginAsync(new LoginRequest { Email = request.Email, Password = request.Password });
               
        }


        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {


            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                _logger.LogWarning("Login attempt with empty email or password");
                throw new UnauthorizedAccessException("Email and password are required");
            }


            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
{
                _logger.LogWarning("Login failed for non-existent user: {Email}", request.Email);
                throw new UnauthorizedAccessException("Invalid credentials");
}
            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!result.Succeeded)
            {
                _logger.LogWarning($"Login failed for user: {request.Email} - Invalid password. Serialized request: {JsonSerializer.Serialize(request)}");
                throw new UnauthorizedAccessException("Invalid credentials");
            }
            var accessToken = await _tokenService.GenerateAccessTokenAsync(user);
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user);
            _logger.LogInformation("User logged in successfully: {Email}", request.Email);
            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresIn = 3600 
            };
        }

        public async Task LogoutAsync(string userId)
        {
            var tokens = _context.RefreshTokens
                .Where(t => t.UserId.ToString() == userId && !t.IsRevoked);

            foreach (var token in tokens)
                token.IsRevoked = true;

            await _context.SaveChangesAsync();
        }

        public async Task<AuthResponse> RefreshTokenAsync(string token, string deviceId,
            string deviceName, string ipAddress, string userAgent)
        {
            var existing = await _context.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsRevoked);

            if (existing == null || existing.ExpiryDate < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid refresh token");

            existing.IsRevoked = true;

            var newAccess = await _tokenService.GenerateAccessTokenAsync(existing.User);
            var newRefresh = await _tokenService.GenerateRefreshTokenAsync(existing.User);

            newRefresh.DeviceId = deviceId;
            newRefresh.DeviceName = deviceName;
            newRefresh.IpAddress = ipAddress;
            newRefresh.UserAgent = userAgent;

            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                AccessToken = newAccess,
                RefreshToken = newRefresh.Token
            };
        }

        public async Task ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
                throw new ApplicationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

}
