using Microsoft.AspNetCore.Mvc;
using HuveKitapProje.Data;
using HuveKitapProje.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HuveKitapProje.Controllers
{
    [Authorize]
    public class KitapController : Controller
    {
        private readonly UygulamaDbContext _context;

        public KitapController(UygulamaDbContext context)
        {
            _context = context;
        }

        // 1. KİTAP VİTRİNİ: Kullanıcıya özel listeleme ve arama
        public async Task<IActionResult> Index(string? arama)
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId == 0) return RedirectToAction("Giris", "Hesap");

            var kitaplarQuery = _context.Kitaplar.Where(k => k.KullaniciId == kullaniciId);

            if (!string.IsNullOrEmpty(arama))
            {
                kitaplarQuery = kitaplarQuery.Where(s => s.Ad.Contains(arama) || s.Yazar.Contains(arama));
            }

            return View(await kitaplarQuery.ToListAsync());
        }

        public IActionResult Ekle() => View();

        [HttpPost]
        public async Task<IActionResult> Ekle(Kitap yeniKitap, IFormFile? kapakDosyasi)
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId != 0)
            {
                // Yerel dosyadan kapak yükleme
                if (kapakDosyasi != null && kapakDosyasi.Length > 0)
                {
                    yeniKitap.KapakResmiUrl = await ResimYukle(kapakDosyasi);
                }

                yeniKitap.KullaniciId = kullaniciId;
                _context.Kitaplar.Add(yeniKitap);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Duzenle(int id)
        {
            var kitap = await _context.Kitaplar.FindAsync(id);
            if (kitap == null || kitap.KullaniciId != GetCurrentUserId()) return NotFound();
            return View(kitap);
        }

        [HttpPost]
        public async Task<IActionResult> Duzenle(Kitap guncelKitap, IFormFile? kapakDosyasi, int? gunlukOkuma)
        {
            var kullaniciId = GetCurrentUserId();
            var dbKitap = await _context.Kitaplar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == guncelKitap.Id);

            if (dbKitap != null && dbKitap.KullaniciId == kullaniciId)
            {
                // 🖼️ PC'den Yeni Resim Seçildiyse Yükle
                if (kapakDosyasi != null && kapakDosyasi.Length > 0)
                {
                    guncelKitap.KapakResmiUrl = await ResimYukle(kapakDosyasi);
                }
                else
                {
                    guncelKitap.KapakResmiUrl = dbKitap.KapakResmiUrl;
                }

                // 📈 Isı Haritası Kaydı (Düzenleme sayfasından gelen okuma verisi)
                if (gunlukOkuma.HasValue && gunlukOkuma > 0)
                {
                    await OkumaKaydiEkle(kullaniciId, gunlukOkuma.Value);
                }

                guncelKitap.KullaniciId = kullaniciId;
                _context.Kitaplar.Update(guncelKitap);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detay(int id)
        {
            var kullaniciId = GetCurrentUserId();

            // Kitap bilgilerini getir
            var kitap = await _context.Kitaplar
                .FirstOrDefaultAsync(k => k.Id == id && k.KullaniciId == kullaniciId);

            if (kitap == null) return NotFound();

            // Kitaba ait alıntıları zaman tüneli için hazırla
            ViewBag.Alintilar = await _context.SosyalIcerikler
                .Where(s => s.KitapId == id)
                .OrderByDescending(s => s.KayitTarihi)
                .ToListAsync();

            return View(kitap);
        }

        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            var kitap = await _context.Kitaplar.FindAsync(id);
            if (kitap != null && kitap.KullaniciId == GetCurrentUserId())
            {
                _context.Kitaplar.Remove(kitap);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // --- YARDIMCI METOTLAR ---

        private async Task OkumaKaydiEkle(int kullaniciId, int sayfa)
        {
            var bugun = DateTime.Now.Date;
            var mevcutLog = await _context.OkumaLoglari
                .FirstOrDefaultAsync(l => l.KullaniciId == kullaniciId && l.Tarih == bugun);

            if (mevcutLog != null)
                mevcutLog.SayfaSayisi += sayfa;
            else
                _context.OkumaLoglari.Add(new OkumaLog { KullaniciId = kullaniciId, Tarih = bugun, SayfaSayisi = sayfa });
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirst("KullaniciId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            return idClaim != null ? int.Parse(idClaim.Value) : 0;
        }

        private async Task<string> ResimYukle(IFormFile dosya)
        {
            var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(dosya.FileName);
            var yol = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/covers", dosyaAdi);

            if (!Directory.Exists(Path.GetDirectoryName(yol)!))
                Directory.CreateDirectory(Path.GetDirectoryName(yol)!);

            using (var stream = new FileStream(yol, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }
            return "/covers/" + dosyaAdi;
        }
    }
}