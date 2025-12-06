using System;
using System.Security.Claims;
using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Services;

public class AccountService(AppDbContext context, UserManager<IdentityUser> userManager) : IAccountService
{
    private readonly AppDbContext _context = context;
    private readonly UserManager<IdentityUser> _userManager = userManager;

    public Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Customer?> GetCustomerByUserIdAsync(string userId)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync( c => c.UserId == userId);
        return customer;
    }
    
    public async Task CreateCustomerOnRegistratonAsync(string userId, string name, DateOnly dateOfBirth)
    {
        var user = await _userManager.FindByIdAsync(userId);

        var customer = new Customer
        {
            UserId = userId,
            Name = name,
            Email = user?.Email ?? "",
            DateOfBirth = dateOfBirth
        };

        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCustomerAsync(string userId, string name, DateOnly dateOfBirth)
    {
        var customer = await _context.Customers.FirstOrDefaultAsync( c => c.UserId == userId) 
            ?? throw new InvalidOperationException($"Customer with userId '{userId}' not found.");

        customer.Name = name;
        customer.DateOfBirth = dateOfBirth;
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetCustomerIdAsync(ClaimsPrincipal user)
    {
        var userId = _userManager.GetUserId(user) ?? throw new Exception("Unable to retrieve userId.");
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.UserId == userId);

        customer ??= await CreateDefaultCustomerAsync(userId, user);

        return customer.Id;
    }

    private async Task<Customer> CreateDefaultCustomerAsync(string userId, ClaimsPrincipal user)
    {
        var identityUser = await _userManager.FindByIdAsync(userId);
        
        var newCustomer = new Customer
        {
            UserId = userId,
            Name = identityUser?.UserName ?? "New User",
            Email = identityUser?.Email ?? user.Identity?.Name ?? "",
            DateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-18))
        };

        _context.Customers.Add(newCustomer);
        await _context.SaveChangesAsync();

        return newCustomer;
    }
}
