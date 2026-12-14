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

        public void OnGet()
        {
            Rapporter = _vagtRapportRepo.GetAllRapportOversigt();
        }
    }
}

