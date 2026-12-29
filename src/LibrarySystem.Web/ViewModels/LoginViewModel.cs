using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Email")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Password")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "RememberMe")]
    public bool RememberMe { get; set; }
}