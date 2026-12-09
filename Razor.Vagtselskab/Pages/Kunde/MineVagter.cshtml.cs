// Udviklet af Ahmad Jakob Meshal
// US8: Kundens oversigt over egne vagter. Herfra "trykker kunden på vagtrapporten".
using Microsoft.AspNetCore.Mvc; // IActionResult og RedirectToPage
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages
using VagtLib; // Klasserne og repos

namespace Razor.Vagtselskab.Pages.Kunde // Navnerum for kundens sider
{ // Start på navnerummet
    public class MineVagterModel : PageModel // Sidens model
    { // Start på klassen
        private readonly IVagtopgaveRepo _opgaveRepo; // Henter vagtopgaverne
        private readonly IBrugerRepo _brugerRepo; // Holdets bruger-repo (til at se om brugeren er kunde)

        public MineVagterModel(IVagtopgaveRepo opgaveRepo, IBrugerRepo brugerRepo) // Konstruktør
        { // Start på konstruktøren
            _opgaveRepo = opgaveRepo; // Gemmer opgave-repo
            _brugerRepo = brugerRepo; // Gemmer bruger-repo
        } // Slut på konstruktøren

        public List<Vagtopgave> Vagtopgaver { get; set; } = new(); // Kundens vagter

        public IActionResult OnGet() // Kører når kunden åbner siden
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Givet at kunden er logget ind
            if (!HttpContext.Session.ErKunde(_brugerRepo)) return RedirectToPage("/IngenAdgang"); // Kun kunder må se siden

            int kundeId = HttpContext.Session.BrugerId()!.Value; // Kundens eget id
            Vagtopgaver = _opgaveRepo.HentForKunde(kundeId).OrderByDescending(o => o.Starttid).ToList(); // Kun egne vagter, nyeste øverst
            return Page(); // Viser siden
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
