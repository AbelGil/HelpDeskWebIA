using HelpDeskWebIA.Entidades;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskWebIA.Datos.Interceptors;

public sealed class ContextoAuditoria : IContextoAuditoria
{
    private TipoExencion? _tipoExencion;

    public bool PermiteEscrituraSinUsuario(Type tipoEntidad, EntityState estado)
    {
        return _tipoExencion switch
        {
            TipoExencion.Arranque => estado == EntityState.Added
                && (tipoEntidad == typeof(Usuario) || tipoEntidad == typeof(Rol)),
            TipoExencion.RegistroPublico => estado == EntityState.Added && tipoEntidad == typeof(Usuario),
            _ => false
        };
    }

    public IDisposable BeginEscriturasDeArranque()
    {
        return CrearAlcance(TipoExencion.Arranque);
    }

    public IDisposable BeginRegistroPublico()
    {
        return CrearAlcance(TipoExencion.RegistroPublico);
    }

    private IDisposable CrearAlcance(TipoExencion tipoExencion)
    {
        TipoExencion? tipoAnterior = _tipoExencion;
        _tipoExencion = tipoExencion;
        return new AlcanceAuditoria(this, tipoAnterior);
    }

    private enum TipoExencion
    {
        Arranque,
        RegistroPublico
    }

    private sealed class AlcanceAuditoria(ContextoAuditoria contexto, TipoExencion? tipoAnterior) : IDisposable
    {
        private bool _estaLiberado;

        public void Dispose()
        {
            if (_estaLiberado)
            {
                return;
            }

            contexto._tipoExencion = tipoAnterior;
            _estaLiberado = true;
        }
    }
}
