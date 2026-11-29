// Udviklet af Ahmad Jakob Meshal
// US1 (Liste vagter): Som administrator vil jeg se en liste over alle vagter,
// så jeg har et overblik over hvilke vagter der skal dækkes.
using Microsoft.AspNetCore.Mvc; // IActionResult og RedirectToPage
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages
using VagtLib; // Klasserne og repos

namespace Razor.Vagtselskab.Pages.Admin // Navnerum for administratorens sider
{ // Start på navnerummet
    public class VagterModel : PageModel // Sidens model
    { // Start på klassen
        private readonly IVagtopgaveRepo _opgaveRepo; // Henter vagtopgaverne

        public VagterModel(IVagtopgaveRepo opgaveRepo) // Konstruktør: repo'et kommer fra Program.cs
        { // Start på konstruktøren
            _opgaveRepo = opgaveRepo; // Gemmer repo'et
        } // Slut på konstruktøren

        public List<Vagtopgave> Vagtopgaver { get; set; } = new(); // Listen som siden viser
        public int AntalManglerBemanding { get; set; } // Hvor mange kommende vagter der mangler folk

        public IActionResult OnGet() // Kører når administratoren åbner vagt-siden
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Givet at administratoren er logget ind
            if (!HttpContext.Session.ErAdministrator()) return RedirectToPage("/IngenAdgang"); // Kun administratorer må se siden

            Vagtopgaver = _opgaveRepo.HentAlle(); // Så skal systemet vise en liste af alle vagter
            AntalManglerBemanding = Vagtopgaver.Count(o => !o.ErAfsluttet && !o.ErFuldtBemandet()); // Tæller kommende vagter der mangler folk
            return Page(); // Viser siden
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
