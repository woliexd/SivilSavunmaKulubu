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
        
    }
}