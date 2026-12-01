namespace CourtConnect.Web.ViewModels;
public record FacilityCard(int Id, string Name, string Sport, decimal HourlyRate, string Description);
public record CatalogueViewModel(IReadOnlyList<FacilityCard> Facilities, string? Query, string? Sport, bool IsSample);
public record ModuleViewModel(string Code, string Owner, string Title, string[] Core, string[] Extras);
