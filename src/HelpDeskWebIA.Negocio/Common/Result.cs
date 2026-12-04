namespace HelpDeskWebIA.Negocio.Common;

public sealed class Result
{
    private Result(bool esExito, string? error, string mensaje)
    {
        EsExito = esExito;
        Error = error;
        Mensaje = mensaje;
    }

    public bool EsExito { get; }

    public string? Error { get; }

    public string Mensaje { get; }

    public static Result Exito(string mensaje = "Operación completada.")
    {
        return new Result(true, null, mensaje);
    }

    public static Result Fallo(string error, string mensaje)
    {
        return new Result(false, error, mensaje);
    }
}
