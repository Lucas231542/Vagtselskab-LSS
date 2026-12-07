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
            if (string.IsNullOrWhiteSpace(rapport))
            {
                ModelState.AddModelError($"rapport_{vagtId}", "Rapporten må ikke være tom.");
            }
        else if (rapport.Length < 40)
            {
                ModelState.AddModelError($"rapport_{vagtId}", "Rapporten skal være mindst 40 tegn lang.");
            }
            if (!ModelState.IsValid)
            {
                int brugerId = HttpContext.Session.GetInt32("BrugerId").Value;
                Vagter = _tildeleVagtRepo.HentMineVagter(brugerId);
                return Page();
            }
            VagtRapport nyrapport = new VagtRapport
            {
                Rapport = rapport,
                VagtId = vagtId,
                BrugerId = HttpContext.Session.GetInt32("BrugerId").Value
            };

            _vagtRapportRepo.CreateVagtRapport(nyrapport);

            return RedirectToPage();
        }
    }

}
