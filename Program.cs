using Microsoft.EntityFrameworkCore;
using HuveKitapProje.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Servis Kaydı (builder.Build'den önce olmalı)
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. MVC Servislerini Ekle
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication("HuveCookie")
    .AddCookie("HuveCookie", options => {
        options.LoginPath = "/Hesap/Giris"; // Giriş yapmamışsa buraya atar
    });
var app = builder.Build();

// 3. HTTP İstek Hattı (Pipeline) Yapılandırması
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication(); // Önce kimlik kontrolü
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();