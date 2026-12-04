namespace HelpDeskWebIA.Negocio.Common;

public sealed class Result<T>
{
    private Result(bool esExito, T? valor, string? error, string mensaje)
    {
        EsExito = esExito;
        Valor = valor;
        Error = error;
        Mensaje = mensaje;
    }

    public bool EsExito { get; }

    public T? Valor { get; }

    public string? Error { get; }

    public string Mensaje { get; }

    public static Result<T> Exito(T valor, string mensaje = "Operación completada.")
    {
        ArgumentNullException.ThrowIfNull(valor);
        return new Result<T>(true, valor, null, mensaje);
    }

    public static Result<T> Fallo(string error, string mensaje)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        return new Result<T>(false, default, error, mensaje);
    }
}
