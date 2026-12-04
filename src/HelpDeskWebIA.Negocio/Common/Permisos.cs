namespace HelpDeskWebIA.Negocio.Common;

public static class Permisos
{
    public static IReadOnlyList<(string Nombre, string Modulo, string Descripcion)> Catalogo { get; } =
        Array.AsReadOnly(new[]
        {
            (Inicio.Ver, "Inicio", Inicio.DescripcionVer),
            (Sesion.Cerrar, "Sesion", Sesion.DescripcionCerrar),
            (Tickets.Acceder, "Tickets", Tickets.DescripcionAcceder)
        });

    public static class Inicio
    {
        public const string Ver = "Inicio.Ver";
        public const string DescripcionVer = "Permite acceder a la página de inicio.";
    }

    public static class Sesion
    {
        public const string Cerrar = "Sesion.Cerrar";
        public const string DescripcionCerrar = "Permite cerrar la sesión autenticada.";
    }

    public static class Tickets
    {
        public const string Acceder = "Tickets.Acceder";
        public const string DescripcionAcceder = "Permite acceder a las funciones de tickets.";
    }
}
