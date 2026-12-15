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
        private IVagtRepo _vagtRepo; // US19: repo der kan slette en vagt

        public VagterModel(IVagtopgaveRepo opgaveRepo, IVagtRepo vagtRepo) // Konstruktør: repo'erne kommer fra Program.cs
        { // Start på konstruktøren
            _opgaveRepo = opgaveRepo; // Gemmer repo'et
            _vagtRepo = vagtRepo; // US19: gemmer repo'et til at slette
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

        // Udviklet af Ahmad Jakob Meshal
        // US19 (Slet vagtopgave): Som administrator vil jeg kunne slette en vagtopgave,
        // så aflyste eller forkerte opgaver ikke ligger i systemet.
        public IActionResult OnPostSlet(int id) // Kører når administratoren trykker på Slet
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            Vagtopgave? opgave = _opgaveRepo.HentMedId(id); // Find vagten der skal slettes
            if (opgave == null) // Hvis vagten ikke findes
            { // Start på if
                TempData["SletFejl"] = "Vagten findes ikke."; // Rød besked
                return RedirectToPage(); // Tilbage til listen
            } // Slut på if

            if (opgave.Tildelinger.Count > 0) // Hvis der er medarbejdere på vagten
            { // Start på if
                TempData["SletFejl"] = "Vagten for " + opgave.Virksomhed + " kan ikke slettes, fordi der er medarbejdere på den. Fjern dem først."; // Rød besked
                return RedirectToPage(); // Tilbage til listen
            } // Slut på if

            if (opgave.Rapporter.Count > 0) // Hvis der er skrevet rapporter om vagten
            { // Start på if
                TempData["SletFejl"] = "Vagten for " + opgave.Virksomhed + " kan ikke slettes, fordi der er skrevet rapporter om den."; // Rød besked
                return RedirectToPage(); // Tilbage til listen
            } // Slut på if

            try // Prøv at slette vagten
            { // Start på try
                _vagtRepo.Delete(id); // Slet vagten i databasen
                TempData["SletBesked"] = "Vagten for " + opgave.Virksomhed + " er slettet."; // Grøn besked
            } // Slut på try
            catch (Exception) // Hvis databasen giver en fejl
            { // Start på catch
                TempData["SletFejl"] = "Vagten kunne ikke slettes. Prøv igen senere."; // Rød besked
            } // Slut på catch

            return RedirectToPage(); // Tilbage til listen
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
