using dotnet_store.Models.Identity;

public class Siparis
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public AppUser? User { get; set; }
    public string? MusteriAdi { get; set; }

    public DateTime Tarih { get; set; }

    public decimal ToplamTutar { get; set; }

    public string? Durum { get; set; }
}
