using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TrailTrack.Core.Models;
using TrailTrack.Services;

namespace TrailTrack.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _um;
        private readonly SignInManager<ApplicationUser> _sm;
        private readonly JwtService _jwt;
        private readonly EmailService _email;
        private readonly VerificationStore _store;

        public AuthController(
            UserManager<ApplicationUser> um,
            SignInManager<ApplicationUser> sm,
            JwtService jwt,
            EmailService email,
            VerificationStore store)
        {
            _um = um; _sm = sm; _jwt = jwt;
            _email = email; _store = store;
        }

        public IActionResult Login() => View();
        public IActionResult Register() => View();

        public IActionResult Verify(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        // POST /api/auth/login
        [HttpPost("/api/auth/login")]
        public async Task<IActionResult> LoginApi([FromBody] LoginDto dto)
        {
            var user = await _um.FindByEmailAsync(dto.Email);
            if (user is null)
                return Unauthorized(new { message = "Email or password is incorrect." });

            var ok = await _sm.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!ok.Succeeded)
                return Unauthorized(new { message = "Email or password is incorrect." });

            return Ok(new
            {
                token = _jwt.GenerateToken(user),
                fullName = user.FullName,
                role = user.Role
            });
        }

        // POST /api/auth/register — Step 1: code bhejo
        [HttpPost("/api/auth/register")]
        public async Task<IActionResult> RegisterApi([FromBody] RegisterDto dto)
        {
            var existing = await _um.FindByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest(new { message = "This email is already registered." });

            _store.SavePendingUser(dto.Email, new PendingUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = dto.Password
            });

            var code = _store.GenerateCode(dto.Email);

            try
            {
                await _email.SendVerificationCodeAsync(dto.Email, dto.FullName, code);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Email could not be sent: {ex.Message}" });
            }

            return Ok(new
            {
                message = "Verification code sent!",
                requiresVerify = true,
                email = dto.Email
            });
        }

        // POST /api/auth/verify — Step 2: code check karo, account banao
        [HttpPost("/api/auth/verify")]
        public async Task<IActionResult> VerifyApi([FromBody] VerifyDto dto)
        {
            bool valid = _store.Verify(dto.Email, dto.Code);
            if (!valid)
                return BadRequest(new { message = "Code is incorrect or expired. Please try again." });

            var pending = _store.GetPendingUser(dto.Email);
            if (pending is null)
                return BadRequest(new { message = "Session expired. Please register again." });

            var user = new ApplicationUser
            {
                FullName = pending.FullName,
                Email = pending.Email,
                UserName = pending.Email,
                Role = "Passenger"
            };

            var result = await _um.CreateAsync(user, pending.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            _store.RemovePendingUser(dto.Email);

            return Ok(new
            {
                token = _jwt.GenerateToken(user),
                fullName = user.FullName,
                role = user.Role,
                message = "Account created successfully!"
            });
        }

        // POST /api/auth/resend
        [HttpPost("/api/auth/resend")]
        public async Task<IActionResult> ResendCode([FromBody] ResendDto dto)
        {
            var pending = _store.GetPendingUser(dto.Email);
            if (pending is null)
                return BadRequest(new { message = "Session expired. Please register again." });

            var code = _store.GenerateCode(dto.Email);

            try
            {
                await _email.SendVerificationCodeAsync(dto.Email, pending.FullName, code);
                return Ok(new { message = "New code sent!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Email could not be sent: {ex.Message}" });
            }
        }
    }

    public record LoginDto(string Email, string Password);
    public record RegisterDto(string FullName, string Email, string Password);
    public record VerifyDto(string Email, string Code);
    public record ResendDto(string Email);
}