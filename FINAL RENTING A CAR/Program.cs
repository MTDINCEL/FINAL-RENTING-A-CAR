var builder = WebApplication.CreateBuilder(args);

// MVC ve Session (Oturum) servislerini ekliyoruz
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika işlem yapılmazsa oturum kapanır
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session kullanımı Authorization'dan ÖNCE olmalıdır
app.UseSession();
app.UseAuthorization();

// BAŞLANGIÇ AYARI: Uygulama açıldığında direkt Giriş ekranına gider
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();