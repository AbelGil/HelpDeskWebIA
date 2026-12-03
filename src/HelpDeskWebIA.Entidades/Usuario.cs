using HelpDeskWebIA.Entidades.Common;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskWebIA.Entidades;

public sealed class Usuario : IdentityUser<int>, IAuditable
{
    public Ulid UrlId { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public int? CreadoPorId { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int? ModificadoPorId { get; set; }

    public bool EstaEliminado { get; set; }

    public DateTime? FechaEliminacion { get; set; }
}
