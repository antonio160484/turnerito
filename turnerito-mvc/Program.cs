using Microsoft.EntityFrameworkCore;
using turnerito_mvc.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// incluir dbcontext
builder.Services.AddDbContext<TurneritoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TurneritoDbContext")));

var app = builder.Build();

// Poblamos la base de datos con datos iniciales (si es que no tiene)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<TurneritoDbContext>();
    DbSeeder.Seed(context);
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
