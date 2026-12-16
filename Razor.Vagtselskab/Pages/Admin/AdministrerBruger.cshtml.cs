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
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Update", "Bruger findes ikke.");
                return RedirectToPage("Brugere");
            }
            Bruger gammelBruger = _brugerRepo.GetById(bruger.BrugerId);

            bruger.Adgangskode = gammelBruger.Adgangskode;
            bruger.ErKunde = gammelBruger.ErKunde; // Rettet af Ahmad Jakob Meshal (US16): kunden beholder sin rolle
            bruger.ErMedarbejder = gammelBruger.ErMedarbejder;
            bruger.ErLeder = gammelBruger.ErLeder;

            Besked = $"{bruger.Navn} oplysninger er opdateret";
            _brugerRepo.Update(bruger);

            return RedirectToPage("Brugere");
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

