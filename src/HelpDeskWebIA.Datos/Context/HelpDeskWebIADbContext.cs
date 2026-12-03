using HelpDeskWebIA.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskWebIA.Datos.Context;

public sealed class HelpDeskWebIADbContext(DbContextOptions<HelpDeskWebIADbContext> options)
    : IdentityDbContext<Usuario, Rol, int>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(HelpDeskWebIADbContext).Assembly);
    }
}
