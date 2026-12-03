using System.Data;
using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HelpDeskWebIA.Datos.Seeders;

public sealed class PermisoInitializer(
    HelpDeskWebIADbContext contexto,
    IContextoAuditoria contextoAuditoria) : IPermisoInitializer
{
    private static readonly string[] RolesIniciales = ["Solicitante", "Agente", "Administrador"];

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        using IDisposable alcance = contextoAuditoria.BeginEscriturasDeArranque();
        await using IDbContextTransaction transaccion = await contexto.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        Dictionary<string, Permiso> permisos = await SynchronizeCatalogAsync(cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
        Dictionary<string, int> roles = await GetRoleIdsAsync(cancellationToken);
        await SynchronizeRolePermissionsAsync(permisos, roles, cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
        await transaccion.CommitAsync(cancellationToken);
    }

    private async Task<Dictionary<string, Permiso>> SynchronizeCatalogAsync(CancellationToken cancellationToken)
    {
        string[] nombresPermisos = Permisos.Catalogo.Select(definicion => definicion.Nombre).ToArray();
        Dictionary<string, Permiso> permisos = await contexto.Permisos
            .IgnoreQueryFilters()
            .Where(permiso => nombresPermisos.Contains(permiso.Nombre))
            .ToDictionaryAsync(permiso => permiso.Nombre, cancellationToken);

        foreach ((string nombre, string modulo, string descripcion) in Permisos.Catalogo)
        {
            if (!permisos.TryGetValue(nombre, out Permiso? permiso))
            {
                permiso = new Permiso { Nombre = nombre };
                contexto.Permisos.Add(permiso);
                permisos.Add(nombre, permiso);
            }

            permiso.Modulo = modulo;
            permiso.Descripcion = descripcion;
            permiso.EstaEliminado = false;
            permiso.FechaEliminacion = null;
        }

        return permisos;
    }

    private async Task<Dictionary<string, int>> GetRoleIdsAsync(CancellationToken cancellationToken)
    {
        Dictionary<string, int> roles = await contexto.Roles
            .Where(rol => rol.Name != null && RolesIniciales.Contains(rol.Name))
            .ToDictionaryAsync(rol => rol.Name!, rol => rol.Id, cancellationToken);
        string? rolFaltante = RolesIniciales.FirstOrDefault(nombre => !roles.ContainsKey(nombre));
        if (rolFaltante is not null)
        {
            throw new InvalidOperationException($"No existe el rol inicial requerido '{rolFaltante}'.");
        }

        return roles;
    }

    private async Task SynchronizeRolePermissionsAsync(
        IReadOnlyDictionary<string, Permiso> permisos,
        IReadOnlyDictionary<string, int> roles,
        CancellationToken cancellationToken)
    {
        int[] idPermisos = permisos.Values.Select(permiso => permiso.Id).ToArray();
        int[] idRoles = roles.Values.ToArray();
        List<RolPermiso> asignaciones = await contexto.RolPermisos
            .IgnoreQueryFilters()
            .Where(asignacion => idRoles.Contains(asignacion.RolId)
                && idPermisos.Contains(asignacion.PermisoId))
            .ToListAsync(cancellationToken);

        foreach (int idRol in idRoles)
        {
            foreach (Permiso permiso in permisos.Values)
            {
                EnsureRolePermission(asignaciones, idRol, permiso.Id);
            }
        }
    }

    private void EnsureRolePermission(List<RolPermiso> asignaciones, int idRol, int idPermiso)
    {
        RolPermiso? asignacion = asignaciones.FirstOrDefault(registro =>
            registro.RolId == idRol && registro.PermisoId == idPermiso);
        if (asignacion is null)
        {
            contexto.RolPermisos.Add(new RolPermiso { RolId = idRol, PermisoId = idPermiso });
            return;
        }

        if (asignacion.EstaEliminado)
        {
            asignacion.EstaEliminado = false;
            asignacion.FechaEliminacion = null;
        }
    }
}
