using Vehiculo3capasBM.Datos;
using Vehiculo3capasBM.Negocio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<VehiculoRepositorio>();
builder.Services.AddScoped<VehiculoServicio>();
builder.Services.AddScoped<MantenimientoRepositorio>();
builder.Services.AddScoped<MantenimientoServicio>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    //app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mantenimiento}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
