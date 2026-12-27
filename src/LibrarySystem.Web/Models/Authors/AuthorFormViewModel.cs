using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models.Authors;

public class AuthorFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Author_Required")]
    [StringLength(100, ErrorMessage = "Author_MaxLength")]
    public string Name { get; set; } = string.Empty;
}