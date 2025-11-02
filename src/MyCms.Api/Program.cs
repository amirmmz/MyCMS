using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MyCms.Infrastructure;
using MyCms.Infrastructure.Repositories;
using MyCms.Application.Posts;
using MyCms.Application.Products;
using FluentValidation.AspNetCore;
using FluentValidation;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// DbContext
var cs = builder.Configuration.GetConnectionString("Default")
         ?? "Server=.;Database=MyCms;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cs));

// MVC + JSON
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});
builder.Services.AddEndpointsApiExplorer();

// 🔧 SwaggerDoc را صراحتاً تعریف کن
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MyCms API", Version = "v1" });
});

// CORS (مبداها را به دلخواه اصلاح کن)
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("AllowLocal", p => p
        .WithOrigins("http://localhost:5173", "http://localhost:5273", "http://localhost:5099")
        .AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddControllers()
    .AddFluentValidation();

builder.Services.AddValidatorsFromAssemblyContaining<MyCms.Application.Validation.ProductUpsertDtoValidator>();
// DI: سرویس‌ها و ریپوها
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IPostRepository, EfPostRepository>();
builder.Services.AddScoped<IProductRepository, EfProductRepository>();
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.File("logs/site-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // برای دیدن جزئیات خطا هنگام build swagger
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyCms API v1");
        c.RoutePrefix = "swagger";
    });
}
app.UseSerilogRequestLogging();
app.UseCors("AllowLocal");
app.UseRouting();
app.UseAuthorization();
app.MapControllers();

// صفحه‌ی خانه → Swagger
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

app.Run();
