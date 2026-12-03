namespace HelpDeskWebIA.Entidades.Common;

public interface IAuditable
{
    DateTime FechaCreacion { get; set; }

    int? CreadoPorId { get; set; }

    DateTime? FechaModificacion { get; set; }

    int? ModificadoPorId { get; set; }

    bool EstaEliminado { get; set; }

    DateTime? FechaEliminacion { get; set; }
}
