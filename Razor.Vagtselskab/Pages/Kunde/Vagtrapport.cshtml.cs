// Udviklet af Ahmad Jakob Meshal
// US8 (Vagt rapport): Som kunde vil jeg åbne vagtrapporten, så jeg kan se hvad der skete på vagten.
using Microsoft.AspNetCore.Mvc; // IActionResult og RedirectToPage
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages
using VagtLib; // Klasserne og repos

namespace Razor.Vagtselskab.Pages.Kunde // Navnerum for kundens sider
{ // Start på navnerummet
    public class VagtrapportModel : PageModel // Sidens model
    { // Start på klassen
        private readonly IRapportvisningRepo _rapportRepo; // Henter rapporten
        private readonly IBrugerRepo _brugerRepo; // Holdets bruger-repo (til at se om brugeren er kunde)

        public VagtrapportModel(IRapportvisningRepo rapportRepo, IBrugerRepo brugerRepo) // Konstruktør
        { // Start på konstruktøren
            _rapportRepo = rapportRepo; // Gemmer rapport-repo
            _brugerRepo = brugerRepo; // Gemmer bruger-repo
        } // Slut på konstruktøren

        public Rapportvisning? Rapport { get; set; } // Rapporten der vises (null hvis den ikke findes)

        public IActionResult OnGet(int id) // Kører når kunden trykker på en rapport. id = rapportens nummer
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Givet at kunden er logget ind
            if (!HttpContext.Session.ErKunde(_brugerRepo)) return RedirectToPage("/IngenAdgang"); // Kun kunder må se siden

            Rapport = _rapportRepo.HentForKunde(id, HttpContext.Session.BrugerId()!.Value); // Kun hvis rapporten hører til kundens egen vagt
            if (Rapport == null) Response.StatusCode = 404; // Ikke fundet (eller en anden kundes rapport)
            return Page(); // "Så vil de blive sendt til en side med den specifikke vagtrapport"
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
