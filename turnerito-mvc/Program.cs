using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using turnerito_mvc.Data;
using turnerito_mvc.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// incluir dbcontext
builder.Services.AddDbContext<TurneritoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TurneritoDbContext")));

builder.Services.AddIdentity<Profesional, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = true;
        options.User.RequireUniqueEmail = false;
    })
    .AddEntityFrameworkStores<TurneritoDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/administracion/acceso";
    options.AccessDeniedPath = "/administracion/acceso";
    options.Cookie.Name = "Turnerito.Admin";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Poblamos la base de datos con datos iniciales (si es que no tiene)
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
