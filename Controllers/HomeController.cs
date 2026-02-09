using System.Net;
using System.Net.Mail;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_store.Models;

namespace dotnet_store.Controllers;

public class HomeController : Controller
{
    private readonly DataContext _context;
    public HomeController(DataContext context)
    {
        _context = context;
    }


public ActionResult Index()
{
    var urunler = _context.Urunler
        .Where(i => i.Aktif)
        .OrderByDescending(i => i.Id)
        .Take(4)
        .Select(i => new UrunGetModel
        {
            Id = i.Id,
            UrunAdi = i.UrunAdi,
            Fiyat = i.Fiyat,
            Resim = i.Resim,
            Aciklama = i.Aciklama
        })
        .ToList();

         var model = new HomeIndexViewModel
    {
        Urunler = urunler,
        Contact = new ContactModel() // 🔥 NULL OLMASIN DİYE
    };

    return View(urunler);

  
}
[HttpPost]
public IActionResult Contact(ContactModel model)
{
    try
    {
        var mail = new MailMessage();

        mail.From = new MailAddress("rdkiletisim@gmail.com");
        mail.To.Add("rdkiletisim@gmail.com");

        mail.Subject = model.Subject;

        mail.Body =
        $"Ad: {model.FullName}\n" +
        $"Email: {model.Email}\n" +
        $"Telefon: {model.Phone}\n\n" +
        $"Mesaj:\n{model.Message}";

        var smtp = new SmtpClient("smtp.gmail.com", 587);
        smtp.Credentials = new NetworkCredential(
            "rdkiletisim@gmail.com",
            "ymzk jmri uthg yamy"
        );

        smtp.EnableSsl = true;

        smtp.Send(mail);

        TempData["Success"] = "Mesaj başarıyla gönderildi.";
    }
    catch (Exception ex)
    {
        TempData["Error"] = "Mail gönderilemedi  " + ex.Message;
    }

    return RedirectToAction("Index");
}

}


    
   

