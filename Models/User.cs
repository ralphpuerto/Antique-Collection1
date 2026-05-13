using System;

namespace Antique_Collection_System.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        public bool IsAdmin => Role == "Admin";

        public override string ToString() => $"{FullName} ({Role})";
    }
}
