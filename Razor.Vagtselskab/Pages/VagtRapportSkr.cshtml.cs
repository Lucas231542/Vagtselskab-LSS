using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using VagtLib;
using static VagtLib.IVagtRapportRepo;

namespace Razor.Vagtselskab.Pages
{
    public class VagtRapport_skrModel : PageModel
    {
        private readonly IVagtRapportRepo _vagtRapportRepo;
        private readonly ITildeleVagtRepo _tildeleVagtRepo;

        public List<VagtRapport> VagtRapporter { get; set; } = new();

        public VagtRapport_skrModel(IVagtRapportRepo vagtRapportRepo, ITildeleVagtRepo tildeleVagtRepo)
        {
            _vagtRapportRepo = vagtRapportRepo;
            _tildeleVagtRepo = tildeleVagtRepo;
        }

        [BindProperty]
        public VagtRapport VagtRapport { get; set; }

    
        public List<Vagt> Vagter { get; set; } = new();
        private bool ErMedarbejder()
        {
            return HttpContext.Session.GetString("ErLoggetInd") == "true" // den kører en bool og tjekker om man er logget ind ved at kigge i session
                && HttpContext.Session.GetString("ErMedarbejder") == "True"; // Den tjekker om dette login er registreret som en Medarbejder 
        }
        public IActionResult OnGet()
        {
            int? brugerId = HttpContext.Session.GetInt32("BrugerId");
            if (brugerId == null)
            {
                // Redirect to Login page or handle the case when BrugerId is not found in session
                TempData["ErrorMessage"] = "Login er krævet for adgang";
                return RedirectToPage("/Login");

            }
            if (!ErMedarbejder())
        {
                TempData["ErrorMessage"] = $"Du har ikke adgang til denne side.";
                return RedirectToPage("/Index");
        }

                
            Vagter = _tildeleVagtRepo.HentMineVagter((int)brugerId);
            return Page();
        }

        public IActionResult OnPostSkrivRapport(int vagtId, string rapport)
        {
            // Rettet af Ahmad Jakob Meshal (US7): samme tjek som i OnGet, så man ikke kan gemme uden login
            int? brugerId = HttpContext.Session.GetInt32("BrugerId"); // Hvem er logget ind?
            if (brugerId == null) // Ikke logget ind
            {
                return RedirectToPage("/Login"); // Til login
            }
            if (!ErMedarbejder()) // Ikke medarbejder
            {
                return RedirectToPage("/IngenAdgang"); // Ingen adgang
            }

            Vagter = _tildeleVagtRepo.HentMineVagter(brugerId.Value); // Medarbejderens egne afsluttede vagter uden rapport
            bool erEgenVagt = false; // Er vagten en af medarbejderens egne?
            foreach (Vagt v in Vagter) // Gå listen igennem
            {
                if (v.VagtId == vagtId) // Fundet
                {
                    erEgenVagt = true; // Så må medarbejderen skrive rapporten
                }
            }
            if (erEgenVagt == false) // Ikke egen vagt (eller der er allerede en rapport)
            {
                TempData["RapportFejl"] = "Du kan kun skrive rapport på dine egne vagter, når de er slut."; // Rød besked
                return RedirectToPage(); // Tilbage til listen
            }

            if (string.IsNullOrWhiteSpace(rapport))
            {
                ModelState.AddModelError($"rapport_{vagtId}", "Rapporten må ikke være tom.");
            }
        else if (rapport.Length < 40)
            {
                ModelState.AddModelError($"rapport_{vagtId}", "Rapporten skal være mindst 40 tegn lang.");
            }
            else if (rapport.Length > 500) // Rettet af Ahmad Jakob Meshal: databasen kan højst gemme 500 tegn
            {
                ModelState.AddModelError($"rapport_{vagtId}", "Rapporten må højst være 500 tegn lang."); // Fejlbesked
            }
            if (!ModelState.IsValid)
            {
                return Page();
            }
            VagtRapport nyrapport = new VagtRapport
            {
                Rapport = rapport,
                VagtId = vagtId,
                BrugerId = brugerId.Value
            };

            _vagtRapportRepo.CreateVagtRapport(nyrapport);

            TempData["RapportBesked"] = "Tak! Din rapport er gemt og sendt til LSS."; // Grøn besked (Ahmad Jakob Meshal)
            return RedirectToPage();
        }
    }

}
