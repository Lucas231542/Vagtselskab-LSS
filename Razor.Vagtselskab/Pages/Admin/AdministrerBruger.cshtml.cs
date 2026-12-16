using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Data.Common; // Bruges til DbException (fejl fra databasen)
using VagtLib;
using static Razor.Vagtselskab.Pages.Admin.BrugereModel;

namespace Razor.Vagtselskab.Pages.Admin
{
    public class AdministrerBrugerModel : PageModel
    {
        private readonly IBrugerRepo _brugerRepo;
        private readonly BrugerService _brugerService;


        public AdministrerBrugerModel(IBrugerRepo brugerRepo)
        {
            _brugerRepo = brugerRepo;
        }

    

        [TempData] public string? Besked { get; set; }
        [BindProperty]
        public Bruger bruger { get; set; }

        // Tilføjet af Ahmad Jakob Meshal (US16): ny adgangskode og fejlbeskeder
        [BindProperty] public string? NyAdgangskode { get; set; } // Tom = brugeren beholder den gamle
        public List<string> Fejl { get; set; } = new List<string>(); // Fejlbeskeder der vises på siden
 

        public IActionResult OnGet(int id)
        {
            // Tilføjet af Ahmad Jakob Meshal: kun admin må åbne siden, fordi den viser brugerens oplysninger
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Sendes til login eller ingen adgang

            bruger = _brugerRepo.GetById(id);

            if (bruger == null)
            {
                return RedirectToPage("Brugere");
            }
            return Page();
        }

        public IActionResult OnPostGem()
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator();
            if (afvis != null) return afvis;

            Bruger? gammelBruger = _brugerRepo.GetById(bruger.BrugerId); // Brugeren, som den er i databasen nu
            if (gammelBruger == null) // Findes brugeren ikke mere?
            {
                return RedirectToPage("Brugere"); // Tilbage til listen
            }

            FindFejl(); // Tjekker felterne (Ahmad Jakob Meshal)
            if (Fejl.Count > 0) return Page(); // Viser fejlene, og intet bliver gemt

            bruger.Adgangskode = gammelBruger.Adgangskode; // Beholder den gamle adgangskode
            if (string.IsNullOrEmpty(NyAdgangskode) == false) bruger.Adgangskode = NyAdgangskode; // Eller gemmer den nye
            bruger.ErKunde = gammelBruger.ErKunde; // Rettet af Ahmad Jakob Meshal (US16): kunden beholder sin rolle
            bruger.ErMedarbejder = gammelBruger.ErMedarbejder;
            bruger.ErLeder = gammelBruger.ErLeder;

            Besked = $"{bruger.Navn} oplysninger er opdateret";
            _brugerRepo.Update(bruger);

            return RedirectToPage("Brugere");
        }

        // Tilføjet af Ahmad Jakob Meshal (US16): tjekker felterne, før brugeren bliver gemt
        private void FindFejl()
        {
            bruger.Navn = (bruger.Navn ?? "").Trim(); // Fjerner mellemrum
            bruger.Email = (bruger.Email ?? "").Trim(); // Fjerner mellemrum
            bruger.Telefonnummer = (bruger.Telefonnummer ?? "").Trim(); // Fjerner mellemrum
            bruger.Brugernavn = (bruger.Brugernavn ?? "").Trim(); // Fjerner mellemrum

            if (bruger.Navn == "" || bruger.Navn.Length > 50) Fejl.Add("Skriv et navn på højst 50 tegn."); // Navn
            if (bruger.Email.Contains("@") == false || bruger.Email.Length > 255) Fejl.Add("Skriv en rigtig e-mail."); // E-mail
            if (bruger.Telefonnummer.Length < 8 || bruger.Telefonnummer.Length > 20) Fejl.Add("Telefonnummeret skal være mindst 8 cifre."); // Telefon
            if (bruger.Brugernavn == "" || bruger.Brugernavn.Length > 50) Fejl.Add("Skriv et brugernavn på højst 50 tegn."); // Brugernavn

            foreach (Bruger b in _brugerRepo.GetAll()) // Går alle brugere igennem
            {
                bool sammeNavn = string.Equals(b.Brugernavn, bruger.Brugernavn, StringComparison.OrdinalIgnoreCase); // Store og små bogstaver er ens
                if (sammeNavn && b.BrugerId != bruger.BrugerId) Fejl.Add("Brugernavnet er allerede i brug."); // En anden bruger har det
            }

            if (string.IsNullOrEmpty(NyAdgangskode) == false) // Kun hvis der er skrevet en ny adgangskode
            {
                if (NyAdgangskode.Length < 8 || NyAdgangskode.Length > 100) Fejl.Add("Den nye adgangskode skal være mellem 8 og 100 tegn."); // Samme regel som ved oprettelse
            }
        }

        public IActionResult OnPostSlet(int id)
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator();
            if (afvis != null) return afvis;
            if (_brugerRepo.GetById(id) == null)
            {
                ModelState.AddModelError("Update", "Bruger findes ikke.");
                return RedirectToPage("Brugere");
            }
            

            Bruger bruger = _brugerRepo.GetById(id)!;
            // Rettet af Ahmad Jakob Meshal (US15): vis en besked i stedet for en fejlside
            try // Prøver at slette brugeren
            {
                _brugerRepo.Delete(id);
            }
            catch (DbException) // Databasen siger nej, fordi andre data bruger brugeren
            {
                TempData["SletFejl"] = $"{bruger.Navn} kan ikke slettes, fordi der er bestillinger, vagter eller feedback, der hører til brugeren."; // Rød besked
                return RedirectToPage("Brugere"); // Tilbage til listen
            }
            Besked = $"{bruger.Navn} er slettet fra systemet.";


            return RedirectToPage("Brugere");
        }



        private IActionResult? AfvisHvisIkkeAdministrator()
        {
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login");
            if (!HttpContext.Session.ErAdministrator()) return RedirectToPage("/IngenAdgang");
            return null;
        }
    }
}

