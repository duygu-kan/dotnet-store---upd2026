namespace dotnet_store.Models;

public class Slider
{
    public int Id { get; set; }
    public string? Baslik { get; set; }
    public String? Aciklama { get; set; }
    public String Resim { get; set; } = null!;
    public int Index { get; set; }
    public bool Aktif { get; set; }

     public string? LinkUrl { get; set; }
    public string? ButtonText { get; set; }
         
}
