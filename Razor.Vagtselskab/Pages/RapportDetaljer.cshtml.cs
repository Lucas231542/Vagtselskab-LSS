using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    // Lavet af Sofyane Amrhar: US12 RapportDetaljer 

    public class RapportDetaljerModel : PageModel
    {
        private readonly IVagtRapportRepo _vagtRapportRepo;
        
        public RapportOversigt Rapport { get; set; }

        public RapportDetaljerModel(IVagtRapportRepo vagtRapportRepo)
        {
            _vagtRapportRepo = vagtRapportRepo;
        }

        public IActionResult OnGet(int id)
        {
            Rapport = _vagtRapportRepo.GetRapportOversigtById(id);

            if (Rapport == null)
            {
                return NotFound();
            }
            _vagtRapportRepo.MarkRapportSomLaest(id);
            return Page();
        }
    }
    
}