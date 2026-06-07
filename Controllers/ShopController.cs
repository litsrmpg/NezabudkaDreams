using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NezabudkaDreams.Data;
using NezabudkaDreams.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;

namespace NezabudkaDreams.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ShopController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        [Authorize]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = _context.Products.Find(productId);
            if (product == null) return NotFound();

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
                existingItem.Quantity += quantity;
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        [Authorize]
        public IActionResult Cart()
        {
            var cart = GetCart();
            return View(cart);
        }

        [Authorize]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction(nameof(Cart));
        }

        [Authorize]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction(nameof(Cart));

            var userId = _userManager.GetUserId(User);
            var user = _context.Users.Find(userId);

            var model = new Order
            {
                DeliveryAddress = user?.Address ?? ""
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction(nameof(Cart));

            ModelState.Remove("OrderDate");
            ModelState.Remove("Status");
            ModelState.Remove("TotalAmount");
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("OrderItems");
            ModelState.Remove("CustomerName");

            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.Status = "Новый";
                order.UserId = _userManager.GetUserId(User);
                order.TotalAmount = cart.Sum(i => i.Price * i.Quantity);

                var user = await _userManager.GetUserAsync(User);
                order.CustomerName = user?.FullName ?? "Неизвестный пользователь";

                order.OrderItems = cart.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Price
                }).ToList();

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                HttpContext.Session.Remove("Cart");

                return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
            }

            return View(order);
        }

        [Authorize]
        public IActionResult OrderConfirmation(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }

        private List<CartItem> GetCart()
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(sessionData))
                return new List<CartItem>();
            return JsonConvert.DeserializeObject<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
        }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}