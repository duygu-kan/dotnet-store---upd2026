namespace dotnet_store.Models;
//veri taşımak için model tanımladık
public class SliderEditModel
{

  public int Id { get; set; }
  public string? Baslik { get; set; }
  public string? Aciklama { get; set; }
  public IFormFile? Resim { get; set; } = null!;
  public String? ResimAdi { get; set; }
  public int Index { get; set; }
  public bool Aktif { get; set; }
    
   public string? LinkUrl { get; set; }
   public string? ButtonText { get; set; }
}