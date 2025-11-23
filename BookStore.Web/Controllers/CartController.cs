using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers
{
    public class CartController(ICartService cartService) : Controller
    {
        private readonly int _currentUserId = 1; // Default: 1, To be changed later
        private readonly ICartService _cartService = cartService;

        // GET: CartController/userId
        public async Task<IActionResult> Index()
        {
            var cartItems = await _cartService.GetCartItemsAsync(_currentUserId);
            return View(cartItems);
        }

        public async Task<IActionResult> AddToCart(int bookId)
        {
            await _cartService.AddToCartAsync(_currentUserId, bookId);
            return RedirectToAction(nameof(BooksController.Index), "Books");
        }

        public async Task<IActionResult> IncreaseQuantity(int id)
        {
            await _cartService.IncreaseQuantityAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DecreaseQuantity(int id)
        {
            await _cartService.DecreaseQuantityAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Remove(int id)
        {
            await _cartService.RemoveItemAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
