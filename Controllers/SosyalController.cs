using Microsoft.AspNetCore.Mvc;
using HuveKitapProje.Data;
using HuveKitapProje.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace HuveKitapProje.Controllers
{
    [Authorize]
    public class SosyalController : Controller
    {
        private readonly UygulamaDbContext _context;

        public SosyalController(UygulamaDbContext context)
        {
            _context = context;
        }

        // Paylaşım Ekleme (Alıntı veya İnceleme)
        [HttpPost]
        public async Task<IActionResult> Ekle(SosyalIcerik yeniIcerik)
        {
            var kullaniciId = GetCurrentUserId();
            if (kullaniciId != 0)
            {
                yeniIcerik.KullaniciId = kullaniciId;
                yeniIcerik.KayitTarihi = DateTime.Now;

                _context.SosyalIcerikler.Add(yeniIcerik);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Home");
        }

        // Paylaşım Silme
        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            var icerik = await _context.SosyalIcerikler.FindAsync(id);
            if (icerik != null && icerik.KullaniciId == GetCurrentUserId())
            {
                _context.SosyalIcerikler.Remove(icerik);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Home");
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirst("KullaniciId") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            return idClaim != null ? int.Parse(idClaim.Value) : 0;
        }
    }
}