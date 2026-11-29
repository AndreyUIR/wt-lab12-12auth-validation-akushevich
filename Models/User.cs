using System.ComponentModel.DataAnnotations;

namespace wt_lab12_12auth_validation_akushevich.Models;

public class User
{
    public int Id { get; set; }

    [Display(Name = "Логин")]
    [Required]
    [StringLength(50)]
    public string Login { get; set; } = "";

    [Display(Name = "Пароль")]
    [Required]
    [StringLength(100, MinimumLength = 4)]
    public string Password { get; set; } = "";
}