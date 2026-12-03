namespace HelpDeskWebIA.Negocio.Interfaces.Services;

public sealed record AccountRegistrationResult(bool EsExito, IReadOnlyList<string> Errores);
