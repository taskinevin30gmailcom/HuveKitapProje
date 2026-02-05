using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HuveKitapProje.Models
{
    public class SosyalIcerik
    {
        public int Id { get; set; }

        // Alıntı mı yoksa İnceleme mi olduğunu tutar
        public required string Tur { get; set; }

        public required string Icerik { get; set; }

        public string? SayfaNo { get; set; }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public int BegenSayisi { get; set; } = 0;

        // --- KRİTİK EKLEME: CS1061 HATASINI ÇÖZEN SATIR ---
        // Veritabanında tabloya eklenmez, sadece o anki kullanıcının 
        // beğenip beğenmediğini tutar
        [NotMapped]
        public bool Begenildi { get; set; }

        // İlişkiler
        public int KitapId { get; set; }
        public Kitap? Kitap { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }
    }
}