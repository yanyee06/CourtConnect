using CourtConnect.Web.Services;
using CourtConnect.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
namespace CourtConnect.Web.Controllers;
// Owner B: read-only sample catalogue is supplied; CRUD/availability remain your work.
public class FacilitiesController(FacilityCatalogue catalogue) : Controller
{
    public async Task<IActionResult> Index(string? q, string? sport, CancellationToken ct)
    {
        var all = await catalogue.GetAsync(ct);
        var filtered = all.Where(f => (string.IsNullOrWhiteSpace(q) || f.Name.Contains(q, StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(sport) || f.Sport.Equals(sport, StringComparison.OrdinalIgnoreCase))).ToArray();
        return View(new CatalogueViewModel(filtered, q, sport, catalogue.IsSample));
    }
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var facility = (await catalogue.GetAsync(ct)).FirstOrDefault(f => f.Id == id);
        return facility is null ? NotFound() : View(facility);
    }
}
