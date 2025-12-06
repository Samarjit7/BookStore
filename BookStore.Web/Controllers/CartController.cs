using BookStore.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers
{
    [Authorize(Roles = "User")]
    public class CartController(ICartService cartService, IAccountService accountService) : Controller
    {
        private readonly IAccountService _accountService = accountService;
        private readonly ICartService _cartService = cartService;
        //private readonly int _currentUserId = 1; // Default: 1, To be changed later

        private async Task<int> GetCustomerId()
        {
            return await _accountService.GetCustomerIdAsync(User);
        }

        // GET: CartController/userId
        public async Task<IActionResult> Index()
        {
            var customerId = await GetCustomerId();
            var cartItems = await _cartService.GetCartItemsAsync(customerId);
            return View(cartItems);
        }

        public async Task<IActionResult> AddToCart(int bookId)
        {
            var customerId = await GetCustomerId();
            await _cartService.AddToCartAsync(customerId, bookId);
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
