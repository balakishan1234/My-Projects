using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LoginDemo.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string? Username { get; set; }

        [BindProperty]
        public string? Password { get; set; }

        public string? Message { get; set; }
        public string? Error { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            // Simple hardcoded login
            if (Username == "admin" && Password == "1234")
            {
                Message = $"Welcome, {Username}!";
            }
            else
            {
                Error = "Invalid username or password.";
            }
        }
    }
}
