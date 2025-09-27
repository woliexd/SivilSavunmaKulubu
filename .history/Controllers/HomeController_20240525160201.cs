using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SivilSavunmaKulubu.Models;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
      
        ApplicationDbContext context
        )
    {

        _context = context;
    }

    public IActionResult Index()
    {
        AnasayfaModel m = new AnasayfaModel();
        m.DuyuruListesi = _context
        .Duyurular
        .Where(x => x.YayinBaslamaTarihi <= DateTime.Now)
        .Take(6)
        .ToList();

        m.EtkinlikListesi = _context.Etkinlikler.ToList();
        return View(m);
    }
}