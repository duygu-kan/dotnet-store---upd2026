using dotnet_store.Models;   // 🔥 BU SATIR ŞART
namespace dotnet_store.Models
{
    public class HomeIndexViewModel
    {
        public List<UrunGetModel> Urunler { get; set; } = new();
        public ContactModel Contact { get; set; } = new();
    }
}
