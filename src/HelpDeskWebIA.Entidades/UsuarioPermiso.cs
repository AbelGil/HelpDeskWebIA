using HelpDeskWebIA.Entidades.Common;

namespace HelpDeskWebIA.Entidades;

public sealed class UsuarioPermiso : EntidadAuditable
{
    public int UsuarioId { get; set; }

    public int PermisoId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public Permiso Permiso { get; set; } = null!;
}
