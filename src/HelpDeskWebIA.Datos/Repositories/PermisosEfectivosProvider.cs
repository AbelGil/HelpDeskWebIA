using HelpDeskWebIA.Datos.Context;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskWebIA.Datos.Repositories;

public sealed class PermisosEfectivosProvider(HelpDeskWebIADbContext contexto) : IPermisosEfectivosProvider
{
    public async Task<IReadOnlyCollection<string>> GetPermisosEfectivosAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<string> permisosPorRol =
            from usuarioRol in contexto.UserRoles
            join rol in contexto.Roles on usuarioRol.RoleId equals rol.Id
            join rolPermiso in contexto.RolPermisos on rol.Id equals rolPermiso.RolId
            where usuarioRol.UserId == usuarioId
            select rolPermiso.Permiso.Nombre;

        IQueryable<string> permisosDirectos = contexto.UsuarioPermisos
            .Where(usuarioPermiso => usuarioPermiso.UsuarioId == usuarioId)
            .Select(usuarioPermiso => usuarioPermiso.Permiso.Nombre);

        return await permisosPorRol
            .Concat(permisosDirectos)
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
