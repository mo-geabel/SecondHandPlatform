using System.ComponentModel.DataAnnotations;

namespace Website.ViewModels
{
    public class PaymentViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Card Name is required")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Card Number is required")]
        [CreditCard] // Built-in validation!
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/([0-9]{2})$", ErrorMessage = "Use MM/YY format")]
        public string ExpirationDate { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^[0-9]{3}$", ErrorMessage = "CVV must be 3 digits")]
        public string Cvv { get; set; } = string.Empty;
    }
}