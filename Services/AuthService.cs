using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Qulens.Models;

namespace Qulens.Services
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(IConfiguration configuration , IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }
        public virtual string GetUserIdFromToken(string token)
        {
          var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token) as JwtSecurityToken;
            var userIdClaim = jsonToken?.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            return userIdClaim ?? string.Empty; 
        }
        public string GetToken(HttpContext httpContext){
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
            {
                return string.Empty;
            }
            return context.Request.Cookies.TryGetValue("AuthToken", out var token) ? token : string.Empty;
      }


        
        public virtual bool IsAuthenticated(HttpContext httpContext)
        {
            var token = httpContext.Request.Cookies["AuthToken"];
            return !string.IsNullOrEmpty(token);
        }
        public virtual string GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            if (string.IsNullOrEmpty(jwtKey))
            {
                throw new ArgumentNullException("Jwt:Key", "JWT Key cannot be null or empty.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
               new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
               new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())

            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public bool Logout(HttpContext httpContext)
        {
            try
            {
            httpContext.Response.Cookies.Delete("AuthToken");
            return true;
            }
            catch
            {
            return false;
            }
        }
        
    }
}