using System.Diagnostics;
using HelpDeskWebIA.Negocio.Common;
using HelpDeskWebIA.Negocio.Interfaces.Services;
using HelpDeskWebIA.Web.Security;
using HelpDeskWebIA.Web.ViewModels.Home;
using HelpDeskWebIA.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskWebIA.Web.Controllers;

public sealed class HomeController(IAccountService accountService) : Controller
{
    [TienePermiso(Permisos.Inicio.Ver)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? nombreCompleto = await accountService.GetNombreCompletoActualAsync(cancellationToken);
        if (nombreCompleto is null)
        {
            return Challenge();
        }

        return View(new HomeViewModel { NombreCompleto = nombreCompleto });
    }

    [TienePermiso(Permisos.Inicio.Ver)]
    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
