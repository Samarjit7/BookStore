using System;
using System.Security.Claims;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Web.Services;

public interface IAccountService
{
    Task<IEnumerable<Customer>> GetAllCustomersAsync();
    Task<Customer?> GetCustomerByUserIdAsync(string userId);
    Task CreateCustomerOnRegistratonAsync(string userId, string name, DateOnly dateOfBirth);
    Task UpdateCustomerAsync(string userId, string name, DateOnly dateOfBirth);
    Task<int> GetCustomerIdAsync(ClaimsPrincipal user);
}
