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
        [Required(ErrorMessage = "Rapport er påkrævet. Mindst 40 tegn")]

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
                return RedirectToPage("/Login");

            }
            if (!ErMedarbejder())
        {
                return RedirectToPage("/Index");
        }

                
            Vagter = _tildeleVagtRepo.HentMineVagter((int)brugerId);
            return Page();
        }

        public IActionResult OnPostSkrivRapport(int vagtId)
        {
        if (!ModelState.IsValid)
            {
                int brugerId = HttpContext.Session.GetInt32("BrugerId").Value;
                Vagter = _tildeleVagtRepo.HentMineVagter(brugerId);
                return Page();
            }
            VagtRapport reapport = new VagtRapport
            {
                Rapport = VagtRapport.Rapport,
                VagtId = vagtId,
                BrugerId = HttpContext.Session.GetInt32("BrugerId").Value
            };

            _vagtRapportRepo.CreateVagtRapport(VagtRapport);

            return RedirectToPage();
        }
    }

}
