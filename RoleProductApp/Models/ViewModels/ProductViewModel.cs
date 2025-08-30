
namespace RoleProductApp.Models.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }         // ID for actions
        public string Name { get; set; }    // Product name
        public decimal Price { get; set; }  // Decrypted price for display
    }

    public class ProductCreateModel
    {
        public string Name { get; set; }

        // Price will be input by user as decimal
        public decimal Price { get; set; }
    }

    public class ProductEditModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
