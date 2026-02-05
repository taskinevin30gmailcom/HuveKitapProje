using System;
using System.ComponentModel.DataAnnotations;

namespace HuveKitapProje.Models
{
    public class OkumaLog
    {
        [Key]
        public int Id { get; set; }

        // Hangi kullanıcının okuma yaptığı
        [Required]
        public int KullaniciId { get; set; }

        // Okumanın yapıldığı tarih (Varsayılan bugün)
        [Required]
        public DateTime Tarih { get; set; } = DateTime.Now.Date;

        // SQL hatasına neden olan kritik sütun
        // HesapController içindeki 'l.SayfaSayisi' ile tam uyumlu olmalı.
        [Required]
        public int SayfaSayisi { get; set; }
    }
}