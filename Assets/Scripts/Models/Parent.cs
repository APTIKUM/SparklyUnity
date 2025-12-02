using System;
using System.Collections.Generic;

namespace Assets.Scripts.Models
{
    public class Parent
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public string AvatarUrl { get; set; }

        public List<Kid> Kids { get; set; } = new List<Kid>();
    }
}
