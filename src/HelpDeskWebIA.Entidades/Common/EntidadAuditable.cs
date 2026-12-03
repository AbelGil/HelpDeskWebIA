namespace HelpDeskWebIA.Entidades.Common;

public abstract class EntidadAuditable : IAuditable
{
    public DateTime FechaCreacion { get; set; }

    public int? CreadoPorId { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int? ModificadoPorId { get; set; }

    public bool EstaEliminado { get; set; }

    public DateTime? FechaEliminacion { get; set; }
}
