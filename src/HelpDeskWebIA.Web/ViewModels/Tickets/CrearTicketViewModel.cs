using System.ComponentModel.DataAnnotations;

namespace HelpDeskWebIA.Web.ViewModels.Tickets;

public sealed class CrearTicketViewModel
{
    [Required(ErrorMessage = "El asunto es obligatorio.")]
    [StringLength(150, ErrorMessage = "El asunto no puede superar los 150 caracteres.")]
    public string Asunto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(4000, ErrorMessage = "La descripción no puede superar los 4000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;
}
