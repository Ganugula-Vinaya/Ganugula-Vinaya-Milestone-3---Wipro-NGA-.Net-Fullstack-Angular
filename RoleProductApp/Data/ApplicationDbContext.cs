
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoleProductApp.Models;

namespace RoleProductApp.Data
{
    // IdentityDbContext gives Identity tables (users, roles, etc.)
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Products table
        public DbSet<Product> Products { get; set; }
    }
}
