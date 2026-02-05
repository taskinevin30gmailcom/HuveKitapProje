namespace HuveKitapProje.Models
{
    public class Kitap
    {
        public int Id { get; set; }
        public required string Ad { get; set; }
        public required string Yazar { get; set; }
        public int SayfaSayisi { get; set; }
        public string? Kategori { get; set; }
        public string? Durum { get; set; }
        public int Puan { get; set; }
        public string? Yorum { get; set; }
        public int KullaniciId { get; set; }
        public string? KapakResmiUrl { get; set; } // Kitap kapağının dosya yolu
                                                   // Models/Kitap.cs içine eklenecek navigasyon özelliği
        public virtual Kullanici? Kullanici { get; set; }
    }
}