using E_Commerce_Discount_Engine.DBContext;
using E_Commerce_Discount_Engine.Migrations;
using E_Commerce_Discount_Engine.Models;
using E_Commerce_Discount_Engine.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Discount_Engine.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly DiscountEngine _discountEngine;
        public CartController(ApplicationDbContext context,DiscountEngine discountEngine)
        {
                _context = context;
            _discountEngine = discountEngine;
        }
        public async Task<IActionResult> IndexAsync()
        {
            var products = await _context.Products.ToListAsync();

            var cartItems = products.Select(p => new Cratitems
            {
                ProductId = p.Id,
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity
            }).ToList();

            var model = new CartViewModel
            {
                Items = cartItems,
                SubTotal = cartItems.Sum(x => x.Price * x.Quantity),
                FinalTotal = _discountEngine.GetFinalTotal(cartItems)
            };

            return View(model);
        }
    }
}
