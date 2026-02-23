using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using weather.Models;

namespace weather.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly List<User> _users = new()
        {
            new User { Username = "varshu", Password = "varshu123", Role = "Admin" },
            new User { Username = "user1", Password = "user123", Role = "User" }
        };

        [HttpPost("login")]
        public IActionResult Login(Loginrequest request)
        {
            //Validate input
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Username and Password are required" });
            }

            //Check if user exists in in-memory list
            var user = _users.FirstOrDefault(u =>
                u.Username == request.Username &&
                u.Password == request.Password);

            //If user not found → return 401
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            //If user found → we will generate token here (next step)

            // Create claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            //Get JWT settings from configuration
            var jwtSettings = HttpContext.RequestServices
                .GetRequiredService<IConfiguration>()
                .GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //Create token
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddSeconds(30),
                signingCredentials: creds
            );

            // Generate token string
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            //Return token
            return Ok(new
            {
                token = tokenString
            });
        }
        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var redirectUrl = Url.Action("GoogleResponse");
            var properties = new AuthenticationProperties
            {
                RedirectUri = redirectUrl
            };

            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }
            [HttpGet("google-response")]
            public async Task<IActionResult> GoogleResponse()
            {
                var result = await HttpContext.AuthenticateAsync(
                    GoogleDefaults.AuthenticationScheme);

                if (!result.Succeeded)
                    return Unauthorized();

                var claims = result.Principal.Identities
                    .FirstOrDefault()?.Claims;

                var email = claims?.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(email))
                    return Unauthorized();

                // Create JWT claims
                var jwtClaims = new[]
                {
        new Claim(ClaimTypes.Name, email),
        new Claim(ClaimTypes.Role, "User")
    };

                var jwtSettings = HttpContext.RequestServices
                    .GetRequiredService<IConfiguration>()
                    .GetSection("Jwt");

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
                );

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: jwtSettings["Issuer"],
                    audience: jwtSettings["Audience"],
                    claims: jwtClaims,
                    expires: DateTime.Now.AddMinutes(30),
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                // Redirect to Angular with token
                return Redirect($"http://localhost:4200/google-success?token={tokenString}");
            }
        }

    }

