using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Website.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string? LastName { get; set; }
        // --- NEW: The Wallet ---
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;


        
        
        // Navigation property for products this user is selling
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}