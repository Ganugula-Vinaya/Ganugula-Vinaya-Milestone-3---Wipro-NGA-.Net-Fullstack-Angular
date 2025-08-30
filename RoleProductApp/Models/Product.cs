
using System.ComponentModel.DataAnnotations;

namespace RoleProductApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }                        // PK
        [Required]
        public string Name { get; set; }                   // Product name
        public string EncryptedPrice { get; set; }         // Encrypted price stored as string
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Timestamp
    }
}
