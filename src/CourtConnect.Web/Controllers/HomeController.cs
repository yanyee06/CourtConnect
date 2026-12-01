using CourtConnect.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace CourtConnect.Web.Controllers;

public class HomeController(FacilityCatalogue catalogue, ILogger<HomeController> logger) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var facilities = await catalogue.GetAsync(cancellationToken);
            var featured = facilities.FirstOrDefault(court =>
                court.Sport.Equals("Badminton", StringComparison.OrdinalIgnoreCase));
            return View(featured);
        }
        catch (SqlException exception)
        {
            logger.LogWarning(exception, "Could not load the featured court.");
            return View();
        }
    }

    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }
}
