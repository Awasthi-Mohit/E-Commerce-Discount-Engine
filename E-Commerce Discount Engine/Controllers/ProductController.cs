using E_Commerce_Discount_Engine.DBContext;
using E_Commerce_Discount_Engine.IRepository;
using E_Commerce_Discount_Engine.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Discount_Engine.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IProduct _product;
        public ProductController(ApplicationDbContext context,IProduct product)
        {
                _context = context; 
                _product= product;
        }
        public async Task<IActionResult> Index()
        {
            var products = await _product.GetAllAsync();
            return View(products);
        }

        [HttpGet]
        public   IActionResult Create()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult>Create(Product product)
        {
            try
            {

                await _product.AddAsync(product);
                return Ok("Product Created");

            }
            catch
            {
                return BadRequest("Product Creation Failed");   
            }
        }
        
    }
}
