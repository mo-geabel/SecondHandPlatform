using System.ComponentModel.DataAnnotations;
using Website.Models; // Needed to recognize 'ProductImage'

namespace Website.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // --- CHANGED: Allow Multiple Files ---
        [Display(Name = "Product Images (Max 5)")]
        public List<IFormFile>? ImageUploads { get; set; }

        // --- CHANGED: Show List of Existing Images in Edit Mode ---
        public List<ProductImage>? CurrentImages { get; set; }
        // This will capture the IDs from the checkboxes
        public List<int>? ImagesToDelete { get; set; }

        // NEW: Tags Selection
        public List<int>? SelectedTagIds { get; set; }
    }
}