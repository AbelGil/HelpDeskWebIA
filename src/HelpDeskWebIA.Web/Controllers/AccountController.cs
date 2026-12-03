using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskWebIA.Web.Controllers;

public sealed class AccountController(IAccountService accountService) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterViewModel modelo,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        AccountRegistrationResult resultado = await accountService.RegisterAsync(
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

            return View(modelo);
        }

        return RedirectToAction("Index", "Home");
    }
}
