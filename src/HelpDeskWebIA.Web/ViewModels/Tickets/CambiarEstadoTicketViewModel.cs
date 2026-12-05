using System.ComponentModel.DataAnnotations;
using HelpDeskWebIA.Entidades.Enums;

namespace HelpDeskWebIA.Web.ViewModels.Tickets;

public sealed class CambiarEstadoTicketViewModel
{
    [Required(ErrorMessage = "El identificador del ticket es obligatorio.")]
    public string UrlId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecciona un estado.")]
    [EnumDataType(typeof(EstadoTicket), ErrorMessage = "El estado seleccionado no es válido.")]
    public EstadoTicket? Estado { get; set; }
}
