using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Web.Models;

public class Customer
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;
    public IdentityUser User { get; set; } = null!;

    [Required]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
    [EmailAddress(ErrorMessage = "Invalid email.")]
    public string Email { get; set; } = null!;

    [Required]
    [CustomValidation(typeof(Customer), nameof(ValidateDateOfBirth))]
    public DateOnly DateOfBirth { get; set; }

    public ICollection<CartItem>? CartItems { get; set; }


    // Custom validator method
    protected static ValidationResult? ValidateDateOfBirth(DateOnly date, ValidationContext context)
    {
        var minDate = new DateOnly(1900, 1, 1);
        var maxDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-13));

        if (date < minDate)
        {
            return new ValidationResult("Date of Birth cannot be earlier than 1900.");
        }
        if (date > maxDate)
        {
            return new ValidationResult("User must be at least 13 years old.");
        }

        return ValidationResult.Success;
    }
}
