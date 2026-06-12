using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TimekeepingSystem.Data;
using TimekeepingSystem.Models;

namespace TimekeepingSystem.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly AppDbContext _context;

        public RegisterModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User User { get; set; }

        public string Message { get; set; }

        public IActionResult OnPost()
        {
            _context.Users.Add(User);
            _context.SaveChanges();

            Message = "Đăng ký thành công";
            return Page();
        }
    }
}