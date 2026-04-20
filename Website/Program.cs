using Website.Data;
using Microsoft.EntityFrameworkCore;
using Website.Models;
using Website.Repositories;
using Website.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Website.Areas.Identity.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// The line that was giving you an error (Works after installing the package above)
builder.Services.AddDatabaseDeveloperPageExceptionFilter(); 
builder.Services.AddScoped<Website.Repositories.Interfaces.IProductRepository, Website.Repositories.ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>() // <--- THIS IS THE MISSING LINE CAUSING THE CRASH
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddScoped<Website.Services.IImageService, Website.Services.LocalImageService>();
// builder.Services.AddScoped<Website.Services.IImageService, Website.Services.S3ImageService>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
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

app.UseAuthorization();

app.MapRazorPages(); // Required for Identity to work!


using (var scope = app.Services.CreateScope())
{
    await Website.Data.DbSeeder.SeedRolesAndAdminAsync(scope.ServiceProvider);
}


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
