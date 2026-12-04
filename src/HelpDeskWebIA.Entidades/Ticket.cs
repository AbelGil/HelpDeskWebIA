using HelpDeskWebIA.Entidades.Common;
using HelpDeskWebIA.Entidades.Enums;

namespace HelpDeskWebIA.Entidades;

public sealed class Ticket : EntidadAuditable
{
    public int Id { get; set; }

    public Ulid UrlId { get; set; }

    public string Asunto { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public EstadoTicket Estado { get; set; } = EstadoTicket.Abierto;

    public int SolicitanteId { get; set; }

    public Usuario Solicitante { get; set; } = null!;
}
