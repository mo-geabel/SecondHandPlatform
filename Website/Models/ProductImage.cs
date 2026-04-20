using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Website.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        [Required]
        public string? ImageUrl { get; set; } // The path (e.g., /images/products/abc.jpg)

        // Foreign Key to Product
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}