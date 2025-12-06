using System;
using BookStore.Web.Data;
using BookStore.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Web.Services;

public class CartService(AppDbContext context) : ICartService
{
    private readonly AppDbContext _context = context;

    public async Task<IEnumerable<CartItem>> GetCartItemsAsync(int customerId)
    {
        var cartItems = await _context.CartItems
                                .Where(i => i.CustomerId == customerId)
                                .Include(i => i.Book)
                                .ToListAsync();
        return cartItems;
    }

    public async Task AddToCartAsync(int customerId, int bookId)
    {
        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(i => i.CustomerId == customerId
                && i.BookId == bookId);

        if (existingItem == null)
        {
            // Create new CartItem
            var newItem = new CartItem
            {
                CustomerId = customerId,
                BookId = bookId,
                Quantity = 1
            };
            await _context.CartItems.AddAsync(newItem);
        }
        // else
        // {
        //     // Increase Quantity of existing CartItem
        //     if (existingItem.Quantity < 5)
        //     {
        //         existingItem.Quantity += 1;
        //     }
        // }
        await _context.SaveChangesAsync();
    }

    public async Task IncreaseQuantityAsync(int cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);

        if (cartItem != null && cartItem.Quantity < 5)
        {
            cartItem.Quantity += 1;
            await _context.SaveChangesAsync();
        }
    }

    public async Task DecreaseQuantityAsync(int cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);

        if (cartItem != null && cartItem.Quantity > 0)
        {
            cartItem.Quantity -= 1;

            if (cartItem.Quantity == 0)
            {
                _context.CartItems.Remove(cartItem);
            }
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveItemAsync(int cartItemId)
    {
        var cartItem = await _context.CartItems.FindAsync(cartItemId);

        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
    }
}
