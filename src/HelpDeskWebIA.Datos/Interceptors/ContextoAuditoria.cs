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
            TipoExencion.Arranque => PermiteEscrituraDeArranque(tipoEntidad, estado),
            TipoExencion.RegistroPublico => tipoEntidad == typeof(Usuario)
                && (estado == EntityState.Added
                    || estado == EntityState.Modified
                    || estado == EntityState.Deleted),
            _ => false
        };
    }

    public IDisposable BeginEscriturasDeArranque()
    {
        return CrearAlcance(TipoExencion.Arranque);
    }

    private static bool PermiteEscrituraDeArranque(Type tipoEntidad, EntityState estado)
    {
        if (tipoEntidad == typeof(Usuario))
        {
            return estado is EntityState.Added or EntityState.Modified;
        }

        if (tipoEntidad == typeof(Rol))
        {
            return estado == EntityState.Added;
        }

        return (tipoEntidad == typeof(Permiso)
                || tipoEntidad == typeof(RolPermiso)
                || tipoEntidad == typeof(UsuarioPermiso))
            && estado is EntityState.Added or EntityState.Modified;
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
