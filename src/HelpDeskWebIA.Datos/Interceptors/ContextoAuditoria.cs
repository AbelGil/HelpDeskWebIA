namespace HelpDeskWebIA.Datos.Interceptors;

public sealed class ContextoAuditoria
{
    private TipoExencion? _tipoExencion;

    public bool PermiteEscrituraSinUsuario => _tipoExencion is not null;

    public IDisposable PermitirEscriturasDeArranque()
    {
        return CrearAlcance(TipoExencion.Arranque);
    }

    public IDisposable PermitirRegistroPublico()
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
