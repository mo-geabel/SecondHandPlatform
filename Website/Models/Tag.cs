using System.ComponentModel.DataAnnotations;

namespace Website.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // e.g., "Vintage", "Bargain"

        // RELATIONSHIP: One Tag has many Products
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}