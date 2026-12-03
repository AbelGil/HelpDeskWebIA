namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public interface IContextoAuditoria
{
    IDisposable BeginEscriturasDeArranque();

    IDisposable BeginRegistroPublico();
}
