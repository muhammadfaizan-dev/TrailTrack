using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TrailTrack.Core.Models;

namespace TrailTrack.Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _um;

        public ProfileController(UserManager<ApplicationUser> um)
        {
            _um = um;
        }

        public IActionResult Index() => View();

        // GET /api/profile/me
        [HttpGet("/api/profile/me")]
        public async Task<IActionResult> GetProfile(
            [FromHeader(Name = "Authorization")] string? auth)
        {
            var user = await GetUserFromToken(auth);
            if (user is null) return Unauthorized();

            return Ok(new
            {
                user.FullName,
                user.Email,
                user.Role
            });
        }

        // POST /api/profile/update-name
        [HttpPost("/api/profile/update-name")]
        public async Task<IActionResult> UpdateName(
            [FromBody] UpdateNameDto dto,
            [FromHeader(Name = "Authorization")] string? auth)
        {
            var user = await GetUserFromToken(auth);
            if (user is null) return Unauthorized();

            user.FullName = dto.FullName;
            await _um.UpdateAsync(user);

            return Ok(new { message = "Name updated successfully!" });
        }

        // POST /api/profile/update-password
        [HttpPost("/api/profile/update-password")]
        public async Task<IActionResult> UpdatePassword(
            [FromBody] UpdatePasswordDto dto,
            [FromHeader(Name = "Authorization")] string? auth)
        {
            var user = await GetUserFromToken(auth);
            if (user is null) return Unauthorized();

            var result = await _um.ChangePasswordAsync(
                user, dto.CurrentPassword, dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    message = result.Errors.First().Description
                });

            return Ok(new { message = "Password changed successfully!" });
        }

        // POST /api/profile/delete
        [HttpPost("/api/profile/delete")]
        public async Task<IActionResult> DeleteAccount(
            [FromHeader(Name = "Authorization")] string? auth)
        {
            var user = await GetUserFromToken(auth);
            if (user is null) return Unauthorized();

            await _um.DeleteAsync(user);

            return Ok(new { message = "Account deleted." });
        }

        // Helper
        private async Task<ApplicationUser?> GetUserFromToken(string? auth)
        {
            if (string.IsNullOrEmpty(auth)) return null;
            var token = auth.Replace("Bearer ", "");
            var handler = new System.IdentityModel.Tokens.Jwt
                              .JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);
            var email = jwt.Claims.FirstOrDefault(c =>
                c.Type == "email" ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
            )?.Value;

            if (email is null) return null;
            return await _um.FindByEmailAsync(email);
        }
    }

    public record UpdateNameDto(string FullName);
    public record UpdatePasswordDto(string CurrentPassword, string NewPassword);
}