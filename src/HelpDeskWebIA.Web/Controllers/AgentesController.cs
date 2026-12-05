using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Agentes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskWebIA.Web.Controllers;

public sealed class AgentesController(IAccountService accountService) : Controller
{
    [TienePermiso(Permisos.Agentes.Crear)]
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CrearAgenteViewModel());
    }

    [TienePermiso(Permisos.Agentes.Crear)]
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearAgenteViewModel modelo, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ClearPassword(modelo);
            return View(modelo);
        }

        AccountRegistrationResult resultado = await accountService.CreateAgentAsync(
            modelo.NombreCompleto,
            modelo.Correo,
            modelo.Contrasena,
            cancellationToken);
        if (!resultado.EsExito)
        {
            foreach (string error in resultado.Errores)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            ClearPassword(modelo);
            return View(modelo);
        }

        TempData["Mensaje"] = "La cuenta de agente se creó correctamente.";
        return RedirectToAction(nameof(Create));
    }

    private void ClearPassword(CrearAgenteViewModel modelo)
    {
        modelo.Contrasena = string.Empty;
        ModelState.Remove(nameof(modelo.Contrasena));
    }
}
