
using Mantenimientos_AD02.Data;
using Mantenimientos_AD02.Repositories;
using Mantenimientos_AD02.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Conexión a la base de datos
builder.Services.AddScoped<Conexion>();

// Repositorios
builder.Services.AddScoped<VehiculoRepository>();
builder.Services.AddScoped<TipoMantenimientoRepository>();
builder.Services.AddScoped<MantenimientoRepository>();

// Servicios
builder.Services.AddScoped<VehiculoService>();
builder.Services.AddScoped<TipoMantenimientoService>();
builder.Services.AddScoped<MantenimientoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mantenimientos}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
