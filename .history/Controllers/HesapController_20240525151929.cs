using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace YesilayKlubu.Controllers
{
    public class HesapController : Controller
    {

        private SignInManager<AppUser> signInManager;
        
        private UserManager<AppUser> userManager;
        public HesapController(SignInManager<AppUser> _s, UserManager<AppUser> _u)
        {
            signInManager = _s;
            userManager = _u;
        }
        public IActionResult Kayit()
        {
            return View();
        }

     }
}