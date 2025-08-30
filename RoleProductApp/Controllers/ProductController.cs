
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoleProductApp.Data;
using RoleProductApp.Models;
using RoleProductApp.Models.ViewModels;
using System.Globalization;

namespace RoleProductApp.Controllers
{
    // Only Admin and Manager can access product pages
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IDataProtector _protector;

        public ProductController(ApplicationDbContext context, IDataProtectionProvider provider)
        {
            _context = context;
            // create a protector (purpose string isolates this protector)
            _protector = provider.CreateProtector("ProductPriceProtector");
        }

        // GET: /Product
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.OrderByDescending(p => p.CreatedAt).ToListAsync();
            // Decrypt price before sending to view
            var vm = products.Select(p => new ProductViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = DecryptPrice(p.EncryptedPrice)
            }).ToList();

            return View(vm);
        }

        // GET: /Product/Create  (Admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: /Product/Create  (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken] // CSRF protection
        public async Task<IActionResult> Create(ProductCreateModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Protect price as string and store
            var encrypted = _protector.Protect(model.Price.ToString(CultureInfo.InvariantCulture));

            var product = new Product
            {
                Name = model.Name,
                EncryptedPrice = encrypted,
                CreatedAt = DateTime.UtcNow
            };

            _context.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Product \"{model.Name}\" has been successfully created!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Edit/5
        [Authorize(Roles = "Admin,Manager")] // Explicitly allow Admin and Manager
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var model = new ProductEditModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = DecryptPrice(product.EncryptedPrice)
            };

            return View(model);
        }

        // POST: /Product/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductEditModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var product = await _context.Products.FindAsync(model.Id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.EncryptedPrice = _protector.Protect(model.Price.ToString(CultureInfo.InvariantCulture));
            _context.Update(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Product \"{model.Name}\" has been successfully updated!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Product/Delete/5  (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Product \"{product.Name}\" has been deleted.";
            return RedirectToAction(nameof(Index));
        }

        // helper to safely decrypt price
        private decimal DecryptPrice(string encrypted)
        {
            if (string.IsNullOrEmpty(encrypted)) return 0m;
            try
            {
                var decrypted = _protector.Unprotect(encrypted);
                return decimal.Parse(decrypted, CultureInfo.InvariantCulture);
            }
            catch
            {
                return 0m; // unable to decrypt
            }
        }
    }
}
