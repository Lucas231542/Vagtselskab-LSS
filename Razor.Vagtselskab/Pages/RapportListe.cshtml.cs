using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    // Lavet af Sofyane Amrhar: US11 RapportListe

    public class RapportListeModel : PageModel
    {
        private readonly IVagtRapportRepo _vagtRapportRepo;
        
        public List<VagtRapport> Rapporter { get; set; } = new List<VagtRapport>();

        public RapportListeModel(IVagtRapportRepo vagtRapportRepo)
        {
            _vagtRapportRepo = vagtRapportRepo;
        }

        public void OnGet()
        {
            Rapporter = _vagtRapportRepo.GetAllVagtRapport();
        }
    }
}

