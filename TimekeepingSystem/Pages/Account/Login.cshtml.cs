using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TimekeepingSystem.Data;

namespace TimekeepingSystem.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;

        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public IActionResult OnPost()
        {
            var user = _context.Users.FirstOrDefault(x =>
                x.Email == Email &&
                x.Password == Password);

            if (user != null)
            {
                return RedirectToPage("/Index");
            }

            Message = "Sai tài khoản hoặc mật khẩu";
            return Page();
        }
    }
}