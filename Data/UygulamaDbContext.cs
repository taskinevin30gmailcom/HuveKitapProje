using Microsoft.EntityFrameworkCore;
using HuveKitapProje.Models;

namespace HuveKitapProje.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kitap> Kitaplar { get; set; }
        public DbSet<SosyalIcerik> SosyalIcerikler { get; set; }
        public DbSet<OkumaLog> OkumaLoglari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Kitap -> Kullanıcı
            modelBuilder.Entity<Kitap>()
                .HasOne(k => k.Kullanici)
                .WithMany()
                .HasForeignKey(k => k.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Sosyal İçerik -> Kitap (Burada Cascade güvenlidir)
            modelBuilder.Entity<SosyalIcerik>()
                .HasOne(s => s.Kitap)
                .WithMany()
                .HasForeignKey(s => s.KitapId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Sosyal İçerik -> Kullanıcı
            modelBuilder.Entity<SosyalIcerik>()
                .HasOne(s => s.Kullanici)
                .WithMany()
                .HasForeignKey(s => s.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. Okuma Log -> Kullanıcı (Bunu da Restrict yapıyoruz ki yol çakışmasın)
            modelBuilder.Entity<OkumaLog>()
                .HasOne<Kullanici>()
                .WithMany()
                .HasForeignKey(o => o.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}