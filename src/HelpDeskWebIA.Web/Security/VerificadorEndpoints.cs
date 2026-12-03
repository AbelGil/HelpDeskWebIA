using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace HelpDeskWebIA.Web.Security;

public static class VerificadorEndpoints
{
    public static IReadOnlyList<string> GetAccionesInvalidas(
        IEnumerable<ControllerActionDescriptor> acciones)
    {
        return acciones
            .Where(EsAccionInvalida)
            .Select(accion => $"{accion.ControllerName}.{accion.ActionName}")
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private static bool EsAccionInvalida(ControllerActionDescriptor accion)
    {
        bool tienePermiso = TieneAtributo<TienePermisoAttribute>(accion);
        bool permiteAnonimo = TieneAtributo<AllowAnonymousAttribute>(accion);
        if (tienePermiso)
        {
            return permiteAnonimo;
        }

        return !permiteAnonimo || !EsAnonimaPermitida(accion.ControllerName, accion.ActionName);
    }

    private static bool TieneAtributo<TAttribute>(ControllerActionDescriptor accion)
        where TAttribute : Attribute
    {
        return accion.MethodInfo.IsDefined(typeof(TAttribute), inherit: true)
            || accion.ControllerTypeInfo.IsDefined(typeof(TAttribute), inherit: true);
    }

    private static bool EsAnonimaPermitida(string controlador, string accion)
    {
        return (controlador, accion) is ("Account", "Login")
            or ("Account", "Register")
            or ("Home", "Error");
    }
}
