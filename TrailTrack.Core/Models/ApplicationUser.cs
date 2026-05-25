using Microsoft.AspNetCore.Identity;

namespace TrailTrack.Core.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Passenger";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}