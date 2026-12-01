using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Mvc;
namespace CourtConnect.Web.Controllers;
// Development-only preview. Does NOT grant an Admin or Member identity.
public class WorkspaceController(IWebHostEnvironment env) : Controller
{
    public IActionResult Index() => env.IsDevelopment() ? View(ModuleRegistry.All) : NotFound();
    public IActionResult Module(string? id)
    {
        if (!env.IsDevelopment() || string.IsNullOrWhiteSpace(id)) return NotFound();
        var module = ModuleRegistry.All.FirstOrDefault(x => x.Code == id.ToUpperInvariant());
        return module is null ? NotFound() : View(module);
    }
}
