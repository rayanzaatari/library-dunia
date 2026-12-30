using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.Models.Categories;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category_Required")]
    [StringLength(100, ErrorMessage = "Category_MaxLength")]
    public string Name { get; set; } = string.Empty;
}