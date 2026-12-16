using Microsoft.AspNetCore.Mvc; // Bruges til IActionResult
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    // Lavet af Sofyane Amrhar: US11 RapportListe

    public class RapportListeModel : PageModel
    {
        private readonly IVagtRapportRepo _vagtRapportRepo;
        
        public List<RapportOversigt> Rapporter { get; set; } = new List<RapportOversigt>();

        public RapportListeModel(IVagtRapportRepo vagtRapportRepo)
        {
            _vagtRapportRepo = vagtRapportRepo;
        }

        // Rettet af Ahmad Jakob Meshal (US11): kun admin må se listen, fordi den også viser rapporter, der ikke er godkendt
        public IActionResult OnGet()
        {
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke admin

            Rapporter = _vagtRapportRepo.GetAllRapportOversigt(); // Henter alle rapporter
            return Page(); // Viser siden
        }
    }
}

