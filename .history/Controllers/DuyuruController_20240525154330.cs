using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace SivilSavunmaKulubu.Controllers
{
    [Route("[controller]")]
    public class DuyuruController : Controller
    {
        private readonly ILogger<DuyuruController> _logger;

        public DuyuruController(ILogger<DuyuruController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
           public IActionResult Ekle()
        {
            Duyuru m = new Duyuru();
            return View(m);
        }
         [HttpPost]
        public async Task<IActionResult> Ekle(Duyuru m)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    contex.Duyurular.Add(m);
                    await contex.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
            }
            catch (System.Exception istisna)
            {
                string mesaj = (istisna.InnerException == null)
                ? istisna.Message : istisna.InnerException.Message;
                ModelState.AddModelError("", mesaj);
            }
            return View(m);
        }
    }
}