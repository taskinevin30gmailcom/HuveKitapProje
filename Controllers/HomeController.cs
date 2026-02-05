using Microsoft.AspNetCore.Mvc;
using HuveKitapProje.Data;
using HuveKitapProje.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace HuveKitapProje.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        // 🏠 ANA SAYFA: Profil, Akış ve İstatistikler
        public IActionResult Index()
        {
            var kullaniciAdi = User.Identity?.Name;
            var kullanici = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi);

            if (kullanici != null)
            {
                var kitaplar = _context.Kitaplar.Where(k => k.KullaniciId == kullanici.Id).ToList();

                // Profil ve Temel Bilgiler
                ViewBag.ProfilResmi = kullanici.ProfilResmiUrl;
                ViewBag.TamAd = kullanici.AdSoyad;

                // İstatistik Motoru
                ViewBag.ToplamKitap = kitaplar.Count;
                ViewBag.ToplamSayfa = kitaplar.Sum(k => k.SayfaSayisi);
                ViewBag.OkunanKitap = kitaplar.Count(k => k.Durum == "Bitti");
                ViewBag.OkumaHedefi = kullanici.OkumaHedefi;

                // Akış (HuveAkış) Verileri
                ViewBag.KullaniciKitaplari = kitaplar;
                ViewBag.Akis = _context.SosyalIcerikler
                    .Include(s => s.Kitap)
                    .Where(s => s.KullaniciId == kullanici.Id)
                    .OrderByDescending(s => s.KayitTarihi)
                    .ToList();

                // Kategori Analiz Grafiği Verileri
                var kategoriData = kitaplar.GroupBy(k => k.Kategori ?? "Belirsiz")
                                           .Select(g => new { Kategori = g.Key, Adet = g.Count() }).ToList();

                ViewBag.KategoriEtiketleri = kategoriData.Select(x => x.Kategori).ToArray();
                ViewBag.KategoriSayilari = kategoriData.Select(x => x.Adet).ToArray();
            }
            return View();
        }

        // 🛡️ GİZLİLİK: Gizlilik Koşulları Sayfası
        public IActionResult Privacy()
        {
            return View();
        }
    }
}