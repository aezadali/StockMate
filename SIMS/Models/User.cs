using System;

namespace SIMS.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Plain text for simplicity per "easy to explain", normally hash
        public string Role { get; set; } = string.Empty; // "Admin" or "Shopkeeper"
    }
}
