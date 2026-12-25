using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace user_management.Pages
{
    public class LoginModel : PageModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public void OnGet()
        {
        }
    }
}
