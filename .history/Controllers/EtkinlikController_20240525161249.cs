using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace projeApp.Controllers
{
    [Authorize(Roles = "Etkinlikler")]
    public class EtkinlikController : Controller
    {
        //yerel değişken olarak veritabanı işlemleri yapan nesne tanımlanıyor
        private ApplicationDbContext contex;
       
        public EtkinlikController(ApplicationDbContext _context)
        {//Dependecy Injection
            //Veritabanı işlemleri için ilgili sınıfın enjekte diyoruz
            contex = _context;
        }

        public IActionResult Index()
        {
            return View(contex.Etkinlikler.ToList());
        }
      
}