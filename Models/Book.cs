using System.ComponentModel.DataAnnotations;

namespace BadApiTest.Models
{
  public class Book
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    [MinLength(1)]
    [RegularExpression(@"^[a-zA-Z0-9\s\-\.\,\'\""]+$", ErrorMessage = "Title contains invalid characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required")]
    [MaxLength(100, ErrorMessage = "Author cannot exceed 100 characters")]
    [MinLength(3)]
    [RegularExpression(@"^[a-zA-Z\s\-\.\,\']+$", ErrorMessage = "Author contains invalid characters")]
    public string Author { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "Price must be non-negative")]
    public decimal? Price { get; set; }
  }
}
