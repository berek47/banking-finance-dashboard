using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Api.ViewModels;

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }
}
