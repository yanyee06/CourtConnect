using Microsoft.AspNetCore.Mvc;
namespace CourtConnect.Web.Controllers;
// Owner A: implement real validation, persistence and cookie issuance here.
// Intentionally no demo login/backdoor or POST that pretends to authenticate.
public class AccountController : Controller
{
    public IActionResult Login() => View();
    public IActionResult Register() => View();
    public IActionResult AccessDenied() { Response.StatusCode = 403; return View(); }
}
