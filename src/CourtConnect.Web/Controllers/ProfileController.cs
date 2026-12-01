using CourtConnect.Web.Models;
using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace CourtConnect.Web.Controllers;
// Owner: Swee Jia. Scope data to authenticated user ID when implementing reads/writes.
[Authorize(Roles = Roles.Member)]
public class ProfileController : Controller
{
    public IActionResult Index() => View("~/Views/Workspace/Module.cshtml", ModuleRegistry.All.Single(m => m.Code == "A"));
}
