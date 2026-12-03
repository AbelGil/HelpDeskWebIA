using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskWebIA.Web.Controllers;

public sealed class AccountController(IAccountService accountService) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        bool inicioCorrecto = await accountService.SignInAsync(
            modelo.Correo,
            modelo.Contrasena,
            recordarSesion: false,
            cancellationToken);
        if (!inicioCorrecto)
        {
            ModelState.AddModelError(string.Empty, "El correo o la contraseña no son válidos.");
            return View(modelo);
        }

        return Url.IsLocalUrl(modelo.ReturnUrl)
            ? LocalRedirect(modelo.ReturnUrl!)
            : RedirectToAction("Index", "Home");
    }

    [TienePermiso(Permisos.Sesion.Cerrar)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await accountService.SignOutAsync(cancellationToken);
        return RedirectToAction(nameof(Login));
    }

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
