namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface IUsuarioActual
{
    bool EstaAutenticado { get; }

    int? UsuarioId { get; }
}
