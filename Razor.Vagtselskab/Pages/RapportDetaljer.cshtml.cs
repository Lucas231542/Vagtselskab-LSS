using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    // Lavet af Sofyane Amrhar: US12 RapportDetaljer 

    public class RapportDetaljerModel : PageModel
    {
        private readonly IVagtRapportRepo _vagtRapportRepo;
        private readonly IFeedbackRepo _feedbackRepo; // Tilføjet af Sofyane Amrhar: US9
        
        public RapportOversigt Rapport { get; set; }
        // Tilføjet af Sofyane Amrhar: US9 (feedback på rapport)
        public List<Feedback> FeedbackListe { get; set; } = new List<Feedback>();

        [BindProperty]
        public string NyFeedback { get; set; }

        public RapportDetaljerModel(IVagtRapportRepo vagtRapportRepo, IFeedbackRepo feedbackRepo)
        {
        
            _vagtRapportRepo = vagtRapportRepo;
            _feedbackRepo = feedbackRepo;
        }

        public IActionResult OnGet(int id)
        {
            Rapport = _vagtRapportRepo.GetRapportOversigtById(id);

            if (Rapport == null)
            {
                return NotFound();
            }
            _vagtRapportRepo.MarkRapportSomLaest(id);
            FeedbackListe = _feedbackRepo.GetByVagtRapportId(id);
            return Page();
        }
        
        // Tilføjet af Sofyane Amrhar: US9 (kunde sender feedback)
        public IActionResult OnPost(int id)
        {
            int? brugerId = HttpContext.Session.BrugerId();
            if (brugerId == null)
            {
                return RedirectToPage("/Login");
            }

            if (!string.IsNullOrWhiteSpace(NyFeedback))
            {
                Feedback feedback = new Feedback
                {
                    VagtRapportId = id,
                    BrugerId = brugerId.Value,
                    Tekst = NyFeedback
                };
                _feedbackRepo.Add(feedback);
            }

            return RedirectToPage(new { id = id });
        }
    }
    
}