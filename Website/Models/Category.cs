using System.ComponentModel.DataAnnotations;

namespace Website.Models 
{
    public class Category
    {
        // Primary Key
        public int Id { get; set; }

        // The name of the category (e.g., "Electronics", "Furniture")
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 50 characters")]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        // Navigation Property: One Category -> Many Products
        // This tells EF Core about the relationship
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}