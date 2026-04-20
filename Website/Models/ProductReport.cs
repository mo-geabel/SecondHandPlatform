using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Website.Models
{
    public class ProductReport
    {
        public int Id { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty; // e.g., "Fake Item", "Harassment"

        [Required]
        public string Description { get; set; } = string.Empty;

        public string? AdminReply { get; set; } // The Admin's response
        public bool IsResolved { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Relationships
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        public string? ReporterId { get; set; }
        [ForeignKey("ReporterId")]
        public virtual ApplicationUser? Reporter { get; set; }
    }
}