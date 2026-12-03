using HelpDeskWebIA.Entidades.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HelpDeskWebIA.Datos.Interceptors;

public sealed class AuditoriaInterceptor(
    IUsuarioActual usuarioActual,
    ContextoAuditoria contextoAuditoria) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        AuditChanges(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        AuditChanges(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void AuditChanges(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        EntityEntry<IAuditable>[] entradas = context.ChangeTracker.Entries<IAuditable>()
            .Where(entrada => entrada.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToArray();
        if (entradas.Length == 0)
        {
            return;
        }

        int? usuarioId = GetUsuarioId(entradas);
        DateTime ahora = DateTime.UtcNow;
        foreach (EntityEntry<IAuditable> entrada in entradas)
        {
            ApplyAuditoria(entrada, usuarioId, ahora);
        }
    }

    private int? GetUsuarioId(EntityEntry<IAuditable>[] entradas)
    {
        int? usuarioId = usuarioActual.UsuarioId;
        if (usuarioActual.EstaAutenticado && usuarioId is null)
        {
            throw new InvalidOperationException("No se pudo determinar el identificador del usuario autenticado.");
        }

        bool escrituraNoPermitida = entradas.Any(entrada =>
            !contextoAuditoria.PermiteEscrituraSinUsuario(entrada.Entity.GetType(), entrada.State));
        if (usuarioId is null && escrituraNoPermitida)
        {
            throw new InvalidOperationException("Las escrituras auditables requieren un usuario autenticado.");
        }

        return usuarioId;
    }

    private static void ApplyAuditoria(
        EntityEntry<IAuditable> entrada,
        int? usuarioId,
        DateTime ahora)
    {
        if (entrada.State == EntityState.Added)
        {
            entrada.Entity.FechaCreacion = ahora;
            entrada.Entity.CreadoPorId = usuarioId;
        }
        else
        {
            entrada.Entity.FechaModificacion = ahora;
            entrada.Entity.ModificadoPorId = usuarioId;
            if (entrada.State == EntityState.Deleted)
            {
                entrada.State = EntityState.Modified;
                entrada.Entity.EstaEliminado = true;
                entrada.Entity.FechaEliminacion = ahora;
            }
        }
    }
}
