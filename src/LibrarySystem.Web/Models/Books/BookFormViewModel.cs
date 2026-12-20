using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.Models.Books;

public class BookFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "ISBN is required.")]
    [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters.")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Book title is required.")]
    [StringLength(200, ErrorMessage = "Book title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please select an author.")]
    public int AuthorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Opening stock cannot be negative.")]
    public int OpeningStock { get; set; }

    public IEnumerable<SelectListItem> Authors { get; set; } = [];

    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}