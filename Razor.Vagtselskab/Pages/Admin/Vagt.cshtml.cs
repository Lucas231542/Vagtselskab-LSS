// Udviklet af Ahmad Jakob Meshal
// US2 (Tildele vagt): Som administrator vil jeg tildele en medarbejder til en vagt, så kunden får en vagt til en opgave.
// US3 (Fjern fra vagtopgave): Som administrator vil jeg fjerne en medarbejder fra en vagtopgave,
// så jeg kan ændre planen, hvis medarbejderen ikke kan komme.
using Microsoft.AspNetCore.Mvc; // IActionResult, RedirectToPage og TempData
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages
using VagtLib; // Klasserne, repos og TildelingService

namespace Razor.Vagtselskab.Pages.Admin // Navnerum for administratorens sider
{ // Start på navnerummet
    public class VagtModel : PageModel // Sidens model
    { // Start på klassen
        private readonly IVagtopgaveRepo _opgaveRepo; // Henter vagten
        private readonly IMedarbejderRepo _medarbejderRepo; // Henter medarbejderne
        private readonly TildelingService _tildelingService; // Reglerne for at tildele og fjerne

        public VagtModel(IVagtopgaveRepo opgaveRepo, IMedarbejderRepo medarbejderRepo, TildelingService tildelingService) // Konstruktør
        { // Start på konstruktøren
            _opgaveRepo = opgaveRepo; // Gemmer opgave-repo
            _medarbejderRepo = medarbejderRepo; // Gemmer medarbejder-repo
            _tildelingService = tildelingService; // Gemmer servicen
        } // Slut på konstruktøren

        public Vagtopgave Vagtopgave { get; set; } = new Vagtopgave(); // Vagten siden handler om
        public List<Medarbejder> Ledige { get; set; } = new(); // Medarbejdere der kan vælges
        public List<Medarbejder> IkkeLedige { get; set; } = new(); // Medarbejdere der er optaget eller har fri

        [TempData] public string? Besked { get; set; } // Beskeden efter Tildel/Fjern (overlever én omdirigering)
        [TempData] public bool BeskedOk { get; set; } // Om beskeden er grøn eller rød

        public IActionResult OnGet(int id) // Kører når siden åbnes, f.eks. /Admin/Vagt/3
        { // Start på metoden
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Givet at administratoren er logget ind
            if (afvis != null) return afvis; // Ellers sendes brugeren væk

            Vagtopgave? opgave = _opgaveRepo.HentMedId(id); // Henter vagten
            if (opgave == null) return NotFound(); // Findes den ikke, vises "ikke fundet"
            Vagtopgave = opgave; // Gemmer vagten til siden

            List<Medarbejder> andre = _medarbejderRepo.HentAlle().Where(m => !opgave.HarMedarbejder(m.Id)).ToList(); // Medarbejdere der ikke allerede står på vagten
            Ledige = andre.Where(m => m.ErLedig(opgave.Starttid, opgave.Sluttid)).ToList(); // Dem der er ledige i tidsrummet
            IkkeLedige = andre.Where(m => !m.ErLedig(opgave.Starttid, opgave.Sluttid)).ToList(); // Dem der ikke er ledige
            return Page(); // Viser siden
        } // Slut på metoden

        public IActionResult OnPostTildel(int id, int medarbejderId) // US2: "Når administratoren angiver en medarbejder"
        { // Start på metoden
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Givet at administratoren er logget ind
            if (afvis != null) return afvis; // Ellers sendes brugeren væk

            TildelingResultat resultat = _tildelingService.TildelMedarbejder(id, medarbejderId, HttpContext.Session.BrugerId()!.Value); // "Så skal systemet koble medarbejderen til vagten"
            Besked = resultat.Besked; // Gemmer beskeden
            BeskedOk = resultat.Ok; // Gemmer om det lykkedes
            return RedirectToPage(new { id }); // Tilbage til samme side (så F5 ikke sender igen)
        } // Slut på metoden

        public IActionResult OnPostFjern(int id, int medarbejderId) // US3: "Når administratoren fjerner angivet medarbejder"
        { // Start på metoden
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Givet at administratoren er logget ind
            if (afvis != null) return afvis; // Ellers sendes brugeren væk

            TildelingResultat resultat = _tildelingService.FjernMedarbejder(id, medarbejderId); // "Så skal systemet fjerne medarbejderen fra vagten"
            Besked = resultat.Besked; // Gemmer beskeden
            BeskedOk = resultat.Ok; // Gemmer om det lykkedes
            return RedirectToPage(new { id }); // Tilbage til samme side
        } // Slut på metoden

        private IActionResult? AfvisHvisIkkeAdministrator() // Fælles tjek for alle tre metoder
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Ikke logget ind: til login
            if (!HttpContext.Session.ErAdministrator()) return RedirectToPage("/IngenAdgang"); // Ikke administrator: ingen adgang
            return null; // Alt i orden
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
