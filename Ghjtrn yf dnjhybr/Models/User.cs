using System.ComponentModel.DataAnnotations;

namespace Ghjtrn_yf_dnjhybr.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Логин / Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Display(Name = "Роль")]
        public string Role { get; set; } = "User"; // "Admin" или "User"
    }
}