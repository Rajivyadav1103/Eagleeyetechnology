using System;
using System.ComponentModel.DataAnnotations;

namespace EagleEyeTechnology.Models
{
    public class PasswordResetToken
    {
        [Key]
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime Expiry { get; set; }
        public string UserEmail { get; set; }
        public bool IsUsed { get; set; }
    }
}
