using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using HuveKitapProje.Data;
using HuveKitapProje.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HuveKitapProje.Controllers
{
    public class HesapController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HesapController(UygulamaDbContext context)
        {
            _context = context;
        }

        // --- GİRİŞ ---
        public IActionResult Giris() => View();

        [HttpPost]
        public async Task<IActionResult> Giris(string kullaniciAdi, string sifre)
        {
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(u => u.KullaniciAdi == kullaniciAdi && u.Sifre == sifre);

            if (kullanici != null)
            {
                var claims = new List<Claim> {
                    new Claim(ClaimTypes.Name, kullanici.KullaniciAdi),
                    new Claim("TamAd", kullanici.AdSoyad ?? ""),
                    new Claim("KullaniciId", kullanici.Id.ToString())
                };

                var identity = new ClaimsIdentity(claims, "HuveCookie");
                await HttpContext.SignInAsync("HuveCookie", new ClaimsPrincipal(identity));
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        // --- KAYIT ---
        public IActionResult Kayit() => View();

        [HttpPost]
        public async Task<IActionResult> Kayit(Kullanici yeniKullanici)
        {
            if (ModelState.IsValid)
            {
                var varMi = await _context.Kullanicilar.AnyAsync(u => u.KullaniciAdi == yeniKullanici.KullaniciAdi);
                if (varMi)
                {
                    ViewBag.Hata = "Bu kullanıcı adı zaten alınmış.";
                    return View(yeniKullanici);
                }

                _context.Kullanicilar.Add(yeniKullanici);
                await _context.SaveChangesAsync();
                return RedirectToAction("Giris");
            }
            return View(yeniKullanici);
        }

        // --- PROFİL VE ISI HARİTASI VERİSİ ---
        [Authorize]
        public async Task<IActionResult> Profil()
        {
            var kullaniciIdStr = User.FindFirst("KullaniciId")?.Value;
            if (string.IsNullOrEmpty(kullaniciIdStr)) return RedirectToAction("Giris");

            int kullaniciId = int.Parse(kullaniciIdStr);
            var kullanici = await _context.Kullanicilar.FindAsync(kullaniciId);

            // Veritabanı sıfırlandığı için kullanıcı bulunamazsa çıkış yaptır
            if (kullanici == null)
            {
                await HttpContext.SignOutAsync("HuveCookie");
                return RedirectToAction("Giris");
            }

            var kitaplar = await _context.Kitaplar.Where(k => k.KullaniciId == kullaniciId).ToListAsync();

            var sonBirYil = DateTime.Now.AddYears(-1);
            var okumaLoglari = await _context.OkumaLoglari
                .Where(l => l.KullaniciId == kullaniciId && l.Tarih >= sonBirYil)
                .Select(l => new { tarih = l.Tarih, okunanSayfa = l.SayfaSayisi })
                .ToListAsync();

            ViewBag.IsiHaritasiVerisi = okumaLoglari;
            ViewBag.YillikToplamSayfa = okumaLoglari.Sum(l => l.okunanSayfa);
            ViewBag.ToplamKitap = kitaplar.Count;
            ViewBag.ToplamSayfa = kitaplar.Sum(k => k.SayfaSayisi);
            ViewBag.OkunanKitap = kitaplar.Count(k => k.Durum == "Bitti");
            ViewBag.OkumaHedefi = kullanici.OkumaHedefi;

            var kategoriler = kitaplar.GroupBy(k => k.Kategori)
                                      .Select(g => new { Tur = g.Key, Adet = g.Count() })
                                      .OrderByDescending(x => x.Adet)
                                      .ToList();

            ViewBag.KategoriEtiketleri = kategoriler.Select(x => x.Tur).ToList();
            ViewBag.KategoriSayilari = kategoriler.Select(x => x.Adet).ToList();

            ViewBag.PuanOrtalamasi = kitaplar.Any(k => k.Puan > 0)
                ? kitaplar.Where(k => k.Puan > 0).Average(k => k.Puan).ToString("0.0")
                : "0.0";

            return View(kullanici);
        }

        [Authorize]
        public async Task<IActionResult> Duzenle()
        {
            var idClaim = User.FindFirst("KullaniciId");
            if (idClaim == null) return RedirectToAction("Giris");

            var kullanici = await _context.Kullanicilar.FindAsync(int.Parse(idClaim.Value));
            return View(kullanici);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Duzenle(Kullanici model, IFormFile? resimDosyasi)
        {
            // Veritabanındaki asıl kullanıcıyı buluyoruz
            var kullanici = await _context.Kullanicilar.FindAsync(model.Id);
            if (kullanici == null) return NotFound();

            // URL kutusu yerine gelen dosyayı kontrol ediyoruz
            if (resimDosyasi != null && resimDosyasi.Length > 0)
            {
                // Dosyaya benzersiz bir isim ver
                var dosyaAdi = $"{Guid.NewGuid()}{Path.GetExtension(resimDosyasi.FileName)}";
                var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                // Klasör yoksa oluştur
                if (!Directory.Exists(klasorYolu)) Directory.CreateDirectory(klasorYolu);

                var tamYol = Path.Combine(klasorYolu, dosyaAdi);
                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await resimDosyasi.CopyToAsync(stream);
                }

                // Veritabanına dosya yolunu yaz (Artık URL değil, yerel yol)
                kullanici.ProfilResmiUrl = "/uploads/" + dosyaAdi;
            }

            // Diğer bilgileri güncelle
            kullanici.AdSoyad = model.AdSoyad;
            kullanici.OkumaHedefi = model.OkumaHedefi;

            await _context.SaveChangesAsync();
            return RedirectToAction("Profil");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> OkumaKaydet(int sayfaSayisi)
        {
            var idClaim = User.FindFirst("KullaniciId");
            if (idClaim == null) return Unauthorized();

            int kullaniciId = int.Parse(idClaim.Value);
            var bugun = DateTime.Now.Date;

            var mevcutLog = await _context.OkumaLoglari
                .FirstOrDefaultAsync(l => l.KullaniciId == kullaniciId && l.Tarih == bugun);

            if (mevcutLog != null)
            {
                mevcutLog.SayfaSayisi += sayfaSayisi;
            }
            else
            {
                var yeniLog = new OkumaLog
                {
                    KullaniciId = kullaniciId,
                    Tarih = bugun,
                    SayfaSayisi = sayfaSayisi
                };
                _context.OkumaLoglari.Add(yeniLog);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Profil");
        }

        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync("HuveCookie");
            return RedirectToAction("Giris");
        }
    }
}