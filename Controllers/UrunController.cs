using dotnet_store.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace dotnet_store.Controllers;

public class UrunController : Controller
{
    // Dependecy Injection => DI
    private readonly DataContext _context;
    public UrunController(DataContext context)
    {
        _context = context;
    }



    public ActionResult Index(int? kategori)
    {
        var query = _context.Urunler.AsQueryable();

        if (kategori != null)
        {
            query = query.Where(i => i.kategoriId == kategori);
        }
      
        var urunler = query.Select(i => new UrunGetModel
        {
            Id = i.Id,
            UrunAdi = i.UrunAdi,
            Fiyat = i.Fiyat,
            Aktif = i.Aktif,
            Anasayfa = i.Anasayfa,
            KategoriAdi = i.Kategori.KategoriAdi,
            Resim = i.Resim,
             Aciklama = i.Aciklama

        }).ToList();

  ViewBag.kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi",kategori);

        return View("List", urunler);
    }


    //http://localhost:5162/urunler/telefon?q=apple
    //route params: url => value
    //query string: q => value

   public ActionResult List(string url, string q)
{
    var query = _context.Urunler
        .Include(i => i.Kategori)
        .Where(i => i.Aktif);

    if (!string.IsNullOrEmpty(url))
    {
        query = query.Where(i => i.Kategori.Url == url);
    }

    if (!string.IsNullOrEmpty(q))
    {
        query = query.Where(i => i.UrunAdi.ToLower().Contains(q.ToLower()));
        ViewData["q"] = q;
    }

    var urunler = query.Select(i => new UrunGetModel
    {
        Id = i.Id,
        UrunAdi = i.UrunAdi,
        Fiyat = i.Fiyat,
        Aktif = i.Aktif,
        Anasayfa = i.Anasayfa,
        KategoriAdi = i.Kategori.KategoriAdi,
        Resim =  i.Resim,
        Aciklama = i.Aciklama
    }).ToList();

    return View(urunler);
}


    public ActionResult Details(int id)

    {
        // var urun = _context.Urunler.FirstOrDefault(i => i.Id == id);
        var urun = _context.Urunler.Find(id);


        if (urun == null)
        {
            return RedirectToAction("List");
        }
        
        ViewData["BenzerUrunler"] = _context.Urunler
                  .Where(i => i.Aktif && i.kategoriId == urun.kategoriId && i.Id != id)
                  .Take(4)
                  .ToList();

        return View(urun);
       

    }

    public ActionResult Create()
    {
        // ViewBag.kategoriler = _context.Kategoriler.ToList();
        ViewBag.kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi");
        return View();
    }

    [HttpPost]
    public async Task<ActionResult> Create(UrunCreateModel model)
    {
        if (model.Resim == null || model.Resim.Length == 0)
        {
            ModelState.AddModelError("", "Resim seçin");
        }


        if (ModelState.IsValid)
        {
            var fileName = Path.GetRandomFileName() + ".jpg";
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await model.Resim!.CopyToAsync(stream);
            }
            var entity = new Urun()
            {
                UrunAdi = model.UrunAdi,
                Aciklama = model.Aciklama,
                Fiyat = model.Fiyat ?? 0,
                Aktif = model.Aktif,
                Anasayfa = model.Anasayfa,
                kategoriId = (int)model.kategoriId!,
                Resim = fileName

            };
            _context.Urunler.Add(entity);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        ViewBag.kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi");
        return View(model);
    }

    public ActionResult Edit(int id)
    {
        var entity = _context.Urunler.Select(i => new UrunEditModel
        {
            Id = i.Id,
            UrunAdi = i.UrunAdi,
            Aciklama = i.Aciklama,
            Aktif = i.Aktif,
            Anasayfa = i.Anasayfa,
            Fiyat = i.Fiyat,
            kategoriId = i.kategoriId,
            ResimAdi = i.Resim
        }).FirstOrDefault(i => i.Id == id);
        
        if (entity == null)
        
            return NotFound();
        
        ViewBag.kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id",
         "KategoriAdi"
         , entity.kategoriId
         );
        return View(entity);
    }

  [HttpPost]
public async Task<IActionResult> Edit(int id, UrunEditModel model)
{
    ViewBag.kategoriler =
        new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi", model.kategoriId);

    if (id != model.Id)
    {
        return View(model);
    }

    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var entity = await _context.Urunler.FindAsync(model.Id);

    if (entity == null)
    {
        return NotFound();
    }

    if (model.Resim != null)
    {
        var fileName = Path.GetRandomFileName() + ".jpg";
        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

        using var stream = new FileStream(path, FileMode.Create);
        await model.Resim.CopyToAsync(stream);

        entity.Resim = fileName;
    }

    entity.UrunAdi = model.UrunAdi;
    entity.Aciklama = model.Aciklama;
    entity.Fiyat = model.Fiyat ?? 0;
    entity.Aktif = model.Aktif;
    entity.Anasayfa = model.Anasayfa;
    entity.kategoriId = (int)model.kategoriId!;

    await _context.SaveChangesAsync();

    TempData["Mesaj"] = $"{entity.UrunAdi} güncellendi.";

    return RedirectToAction("Edit", new { id = entity.Id });
}

    
  // GET: Urun/Delete/5
[HttpGet]
public IActionResult Delete(int id)
{
    var entity = _context.Urunler.FirstOrDefault(i => i.Id == id);
    if (entity == null)
        return RedirectToAction("Index");

    return View(entity);
}

// POST: Urun/Delete/5
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult DeleteConfirm(int id)
{
    var entity = _context.Urunler.FirstOrDefault(i => i.Id == id);
    if (entity != null)
    {
        _context.Urunler.Remove(entity);
        _context.SaveChanges();
        TempData["Mesaj"] = $"{entity.UrunAdi} isimli ürün silindi.";
    }

    return RedirectToAction("Index");
}


    

}