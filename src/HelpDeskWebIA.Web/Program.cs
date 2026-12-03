using HelpDeskWebIA.Datos;
using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web;
using HelpDeskWebIA.Web.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddNegocio();
builder.Services.AddDatos(builder.Configuration);
builder.Services.AddWeb();
builder.Services.AddIdentityCore<Usuario>(opciones => opciones.User.RequireUniqueEmail = true)
    .AddRoles<Rol>()
    .AddEntityFrameworkStores<HelpDeskWebIADbContext>();
builder.Services.AddScoped<IdentityInitializer>();
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<HelpDeskWebIADbContext>()
    .SetApplicationName("HelpDeskWebIA");
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (IServiceScope alcance = app.Services.CreateScope())
{
    IdentityInitializer inicializador = alcance.ServiceProvider.GetRequiredService<IdentityInitializer>();
    await inicializador.InitializeAsync();
    IPermisoInitializer inicializadorPermisos = alcance.ServiceProvider.GetRequiredService<IPermisoInitializer>();
    await inicializadorPermisos.InitializeAsync();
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
