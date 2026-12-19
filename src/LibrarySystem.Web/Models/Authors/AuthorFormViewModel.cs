using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models.Authors;

public class AuthorFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Author name is required.")]
    [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;
}