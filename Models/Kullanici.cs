namespace HuveKitapProje.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public required string KullaniciAdi { get; set; }
        public required string Sifre { get; set; }
        public required string AdSoyad { get; set; }
        public int OkumaHedefi { get; set; }
        public string? ProfilResmiUrl { get; set; }
    }
}