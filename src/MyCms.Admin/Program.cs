using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using MyCms.Application.Posts;
using MyCms.Application.Products;
using MyCms.Infrastructure;
using MyCms.Infrastructure.Repositories;
using System.Globalization;
using Microsoft.Extensions.FileProviders;
using MyCms.Application.Common;
using MyCms.Infrastructure.Storage;
using MyCms.Application.Orders;
using MyCms.Application.Categories;
using FluentValidation.AspNetCore;
using FluentValidation;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opt =>
{
    opt.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// کوکی و مسیرهای ورود/عدم دسترسی
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/account/login";
    o.AccessDeniedPath = "/account/denied";
    o.SlidingExpiration = true;
});

builder.Services.AddAuthorization(opts =>
{
    opts.AddPolicy("AdminOnly", p => p.RequireRole("Admin", "Owner"));
});
builder.Services.AddLocalization();
builder.Services.AddControllersWithViews();

builder.Services.AddControllersWithViews()
    .AddFluentValidation(); // اتوماتیک ModelState

builder.Services.AddValidatorsFromAssemblyContaining<MyCms.Application.Validation.ProductUpsertDtoValidator>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();
// Repository
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();

// Repositories (Infrastructure)
builder.Services.AddScoped<IPostRepository, EfPostRepository>();
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
var mediaRoot = Path.Combine(builder.Environment.ContentRootPath, "media"); // یک پوشه‌ی مشترک کنار هر اپ
builder.Services.AddSingleton<IFileStorage>(sp => new LocalFileStorage(mediaRoot, "/media"));

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.File("logs/site-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

// (اختیاری) اگر در گام ۱ دارید، بماند
await DbSeeder.SeedAsync(app.Services);

var cultures = new[] { new CultureInfo("fa-IR") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("fa-IR"),
    SupportedCultures = cultures,
    SupportedUICultures = cultures
});

Directory.CreateDirectory(mediaRoot);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(mediaRoot),
    RequestPath = "/media"
});

app.UseRouting();
//app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
