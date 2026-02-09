using dotnet_store.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_store.Controllers;


// [Authorize(Roles = "Admin")]

public class AdminController : Controller
{
    private readonly DataContext _context;

    public AdminController(DataContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var urunler = _context.Urunler.Select(x => new UrunGetModel 
        { 
            Id = x.Id, 
            UrunAdi = x.UrunAdi, 
            Fiyat = x.Fiyat,
            Aktif = x.Aktif
        }).ToList();
        
        return View(urunler);
    }

    public IActionResult Urunler()
     {
        var urunler = _context.Urunler.Select(x => new UrunGetModel 
         { 
             Id = x.Id, 
             UrunAdi = x.UrunAdi, 
             Fiyat = x.Fiyat,
             Aktif = x.Aktif
         }).ToList();
        
        return View("~/Views/Urun/List.cshtml", urunler);
    }

    public IActionResult Kategoriler()
    {
        var kategoriler = _context.Kategoriler.Select(x => new 
        { 
            x.Id,
            x.KategoriAdi,
            x.Url,
            UrunSayisi = _context.Urunler.Count(u => u.kategoriId == x.Id)
        }).ToList();
        
        return View("~/Views/Kategori/Index.cshtml", kategoriler);
    }

    public IActionResult Siparisler()
    {
        return View("~/Views/Admin/Siparis/Index.cshtml");
    }

    public IActionResult Kullanicilar()
    {
        return View("~/Views/Admin/Kullanici/Index.cshtml");
    }
}
