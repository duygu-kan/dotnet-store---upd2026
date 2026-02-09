using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using dotnet_store.Models;

public class SepetController : Controller
{
    private readonly DataContext _context;

    public SepetController(DataContext context)
    {
        _context = context;
    }

    public IActionResult Ekle(int id)
    {
        var urun = _context.Urunler.FirstOrDefault(x => x.Id == id);
        if (urun == null) return RedirectToAction("Index", "Home");

        var sepet = GetSepet();

        var item = sepet.FirstOrDefault(x => x.UrunId == id);
        if (item == null)
        {
            sepet.Add(new SepetItem
            {
                UrunId = urun.Id,
                UrunAdi = urun.UrunAdi,
                Fiyat = (decimal)urun.Fiyat,
                Adet = 1
            });
        }
        else
        {
            item.Adet++;
        }

        SaveSepet(sepet);
        return RedirectToAction("Index");
    }

    public IActionResult Index()
    {
        return View(GetSepet());
    }

   private List<SepetItem> GetSepet()
{
    var json = HttpContext.Session.GetString("Sepet");

    if (string.IsNullOrEmpty(json))
        return new List<SepetItem>();

    return JsonConvert.DeserializeObject<List<SepetItem>>(json)
           ?? new List<SepetItem>();
}


    private void SaveSepet(List<SepetItem> sepet)
    {
        HttpContext.Session.SetString("Sepet",
            JsonConvert.SerializeObject(sepet));
    }
}
