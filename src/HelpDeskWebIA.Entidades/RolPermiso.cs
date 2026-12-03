using HelpDeskWebIA.Entidades.Common;

namespace HelpDeskWebIA.Entidades;

public sealed class RolPermiso : EntidadAuditable
{
    public int RolId { get; set; }

    public int PermisoId { get; set; }

    public Rol Rol { get; set; } = null!;

    public Permiso Permiso { get; set; } = null!;
}
