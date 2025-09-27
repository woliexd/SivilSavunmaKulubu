using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//veritabanı
var connectionString = builder.Configuration.GetConnectionString("VeriYolu");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
//kimlik işlemleri
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
    //giriş ve hata sayfalarını tanımlıyoruz
builder.Services.ConfigureApplicationCookie(options =>
        {

            options.LoginPath = "/Hesap/Index";  
            options.LogoutPath = "/Hesap/Cikis";
            options.AccessDeniedPath = "/Hesap/YetkiHatasi";
        });

///eklenen kodlar bundan önce eklenmeli
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
//bunu ekleyerek üyelik sistemi desteği katıyoruz
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
