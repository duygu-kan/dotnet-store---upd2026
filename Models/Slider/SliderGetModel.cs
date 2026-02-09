namespace dotnet_store.Models;
//veri taşımak için model tanımladık
public class SliderGetModel
{
    
       public int Id { get; set; }
    public string? Baslik { get; set; }
   
    public String Resim { get; set; } = null!;
    public int Index { get; set; }
    public bool Aktif { get; set; }
}