using System.Linq.Expressions;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Entidades.Common;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HelpDeskWebIA.Datos.Context;

public sealed class HelpDeskWebIADbContext(DbContextOptions<HelpDeskWebIADbContext> options)
    : IdentityDbContext<Usuario, Rol, int>(options), IDataProtectionKeyContext
{
    public DbSet<Permiso> Permisos => Set<Permiso>();

    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();

    public DbSet<UsuarioPermiso> UsuarioPermisos => Set<UsuarioPermiso>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(HelpDeskWebIADbContext).Assembly);
        ApplyFiltrosDeBorradoLogico(builder);
    }

    private static void ApplyFiltrosDeBorradoLogico(ModelBuilder builder)
    {
        foreach (IMutableEntityType entidad in builder.Model.GetEntityTypes()
                     .Where(entidad => typeof(IAuditable).IsAssignableFrom(entidad.ClrType)))
        {
            ParameterExpression parametro = Expression.Parameter(entidad.ClrType, "entidad");
            MemberExpression estaEliminado = Expression.Property(parametro, nameof(IAuditable.EstaEliminado));
            BinaryExpression noEliminado = Expression.Equal(estaEliminado, Expression.Constant(false));
            builder.Entity(entidad.ClrType).HasQueryFilter(Expression.Lambda(noEliminado, parametro));
        }
    }
}
