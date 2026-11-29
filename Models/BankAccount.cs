using System.ComponentModel.DataAnnotations;

namespace wt_lab12_12auth_validation_akushevich.Models;

public class BankAccount
{
    public int Id { get; set; }

    [Display(Name = "Владелец")]
    [Required(ErrorMessage = "Укажите владельца счёта")]
    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    public string OwnerName { get; set; } = string.Empty;

    [Display(Name = "Номер счёта")]
    [Required(ErrorMessage = "Укажите номер счёта")]
    [StringLength(34, MinimumLength = 6, ErrorMessage = "Номер счёта: от 6 до 34 символов")]
    public string AccountNumber { get; set; } = string.Empty;

    [Display(Name = "Баланс (BYN)")]
    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "Баланс должен быть от 0 до 1 000 000 000")]
    public decimal Balance { get; set; }

    [Display(Name = "Счёт активен")]
    public bool IsActive { get; set; }

    [Display(Name = "Описание")]
    [StringLength(500, ErrorMessage = "Описание не более 500 символов")]
    public string? Description { get; set; }
}