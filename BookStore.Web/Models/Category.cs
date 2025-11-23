using System;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(40, ErrorMessage = "Category name cannot exceed 40 characters.")]
    public string Name { get; set; } = null!;

    // Optional: URL-friendly slug for clean URLs
    [StringLength(40)]
    public string? Slug { get; set; }

    // Navigation property for related books
    public ICollection<Book>? Books { get; set; }
}
