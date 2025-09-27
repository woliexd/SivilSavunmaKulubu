using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
//using YesilayKlubu.Models;

namespace YesilayKlubu.Controllers
{
  //  [Authorize(Roles ="Yetkiler")]
    public class YetkiController : Controller
    {

      
        private UserManager<AppUser> userManager;
        private RoleManager<IdentityRole> roleManager;
        public YetkiController(
                                UserManager<AppUser> _userManager,
                                RoleManager<IdentityRole> _roleManager
                                )
        {
            userManager = _userManager;
            roleManager = _roleManager;
        }

        public IActionResult Index()
        {
            var yetkiler = roleManager.Roles.ToList();
            return View(yetkiler);
        }
        public IActionResult Yeni()
        {
            return View();
        }
    }
}