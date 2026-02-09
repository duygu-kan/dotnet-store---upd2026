using Microsoft.AspNetCore.Mvc;
using dotnet_store.Models;

namespace dotnet_store.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SiparisController : Controller
    {
        private readonly DataContext _context;

        public SiparisController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var siparisler = _context.Siparisler
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(siparisler);
        }
    }
}
