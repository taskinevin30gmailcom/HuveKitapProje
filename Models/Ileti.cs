namespace HuveKitapProje.Models
{
    public class Ileti
    {
        public int Id { get; set; }
        public required string Tur { get; set; } // "Alıntı", "İnceleme" veya "İleti"
        public required string Icerik { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public int KitapId { get; set; }
        public Kitap? Kitap { get; set; } // Hangi kitap hakkında?
        public int KullaniciId { get; set; }
    }
}