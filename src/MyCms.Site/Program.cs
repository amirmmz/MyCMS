using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using MyCms.Application.Categories;
using MyCms.Application.Common;
using MyCms.Application.Orders;
using MyCms.Application.Posts;
using MyCms.Application.Products;
using MyCms.Infrastructure;
using MyCms.Infrastructure.Repositories;
using MyCms.Infrastructure.Storage;
using MyCms.Site.Services;
using Serilog;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews().AddFluentValidation();

// Session + Cart
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.Cookie.Name = ".MyCms.Admin.Session";
    o.IdleTimeout = TimeSpan.FromMinutes(30);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});


builder.Services.AddValidatorsFromAssemblyContaining<MyCms.Application.Validation.ProductUpsertDtoValidator>();

builder.Services.AddLocalization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICartService, SessionCartService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();
// Repository
builder.Services.AddScoped<IOrderRepository, EfOrderRepository>();



Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.File("logs/site-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();





var mediaRoot = Path.Combine(builder.Environment.ContentRootPath, "media"); // یک پوشه‌ی مشترک کنار هر اپ
builder.Services.AddSingleton<IFileStorage>(sp => new LocalFileStorage(mediaRoot, "/media"));

// Repositories (Infrastructure)
builder.Services.AddScoped<IPostRepository, EfPostRepository>();
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddHealthChecks()
    .AddSqlServer(builder.Configuration.GetConnectionString("Default")!);
builder.Services.AddOutputCache();

var app = builder.Build();

app.MapHealthChecks("/health");         // 200 OK when healthy
app.MapHealthChecks("/health/ready");
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/500");
    app.UseStatusCodePagesWithReExecute("/error/{0}");
}
app.UseOutputCache();
app.UseSerilogRequestLogging(); // لاگ هر درخواست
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

app.UseSession(); // ← یادت نره

app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();
app.Run();
