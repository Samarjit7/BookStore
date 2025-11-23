using System;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class CartItem
{
    public int Id { get; set; }

    [Required]
    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    [Required]
    public int BookId { get; set; }

    public Book? Book { get; set; }

    [Range(1, 5, ErrorMessage = "Quantity must be between 1 and 5.")]
    public int Quantity { get; set; } = 1;

    public DateTime DateAdded { get; set; } = DateTime.Now;
}
