using System;
using BookStore.Web.Models;

namespace BookStore.Web.Services;

public interface ICartService
{
    Task<IEnumerable<CartItem>> GetCartItemsAsync(int customerId);
    Task AddToCartAsync(int customerId, int bookId);
    Task IncreaseQuantityAsync(int cartItemId);
    Task DecreaseQuantityAsync(int cartItemId);
    Task RemoveItemAsync(int cartItemId);
}
