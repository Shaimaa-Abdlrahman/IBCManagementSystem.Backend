using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Identity;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Identity
{
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;

        public UserContext(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        public bool CheckIfUserAuthorized()
        {
            var request = _httpContextAccessor.HttpContext.Request;

            // First check if the header exists
            if (!request.Headers.TryGetValue("Authorization", out var authHeader))
                return false;

            // Ensure it starts with "Bearer "
            if (!authHeader.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return false;

            // Extract the token
            var token = authHeader.ToString().Substring("Bearer ".Length).Trim();

            // Get the token validation parameters from DI
            var tokenValidationParams = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidIssuer = _configuration["JwtSettings:Issuer"],
                ValidAudience = _configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]))
            };

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                tokenHandler.ValidateToken(token, tokenValidationParams, out _);
                return true;
            }
            catch (SecurityTokenException)
            {
                return false;
            }
        }


    }
}
