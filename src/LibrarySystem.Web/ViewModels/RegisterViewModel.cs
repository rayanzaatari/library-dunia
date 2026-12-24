
using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "FullName")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Email")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Password")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "ConfirmPassword")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Validation_ConfirmPassword")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
