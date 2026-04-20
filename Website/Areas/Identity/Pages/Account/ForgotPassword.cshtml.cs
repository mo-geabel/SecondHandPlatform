using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Website.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        public void OnGet()
        {
            Input = new InputModel();
        }

        [BindProperty]
        public required InputModel Input { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string? Email { get; set; }
        }
    }
}
