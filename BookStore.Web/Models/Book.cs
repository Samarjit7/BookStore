using System;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = null!;

    [Required]
    [StringLength(100, ErrorMessage = "Author cannot exceed 100 characters.")]
    public string Author { get; set; } = null!;

    // Foreign key to Category
    [Required]
    public int CategoryId { get; set; }
    // Navigation property
    public Category? Category { get; set; }

    [Required]
    [Range(1600, 2100, ErrorMessage = "Year must be between 1600 and 2100.")]
    public int YearPublished { get; set; }

    [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
    public string? Description { get; set; } = String.Empty;
}
