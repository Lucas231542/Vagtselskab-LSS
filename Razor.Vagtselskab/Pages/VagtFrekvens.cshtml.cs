using Microsoft.AspNetCore.Mvc; // Bruges til IActionResult
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages;

public class VagtFrekvensModel : PageModel
{
    private readonly IVagtRepo _vagtRepo;

    public DateTime Fra { get; set; } = DateTime.Today;
    public DateTime Til { get; set; } = DateTime.Today.AddDays(30);
    public Dictionary<string, int> Antal { get; set; } = new Dictionary<string, int>();

    public VagtFrekvensModel(IVagtRepo vagtRepo)
    {
        _vagtRepo = vagtRepo;
    }

    // Rettet af Ahmad Jakob Meshal (US10): kun admin må se siden
    public IActionResult OnGet(DateTime? fra, DateTime? til)
    {
        if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
        if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke admin

        if (fra.HasValue) Fra = fra.Value;
        if (til.HasValue) Til = til.Value;
        Antal = _vagtRepo.GetAntalVagterPrVirksomhed(Fra, Til.AddDays(1));
        return Page(); // Viser siden
    }
}