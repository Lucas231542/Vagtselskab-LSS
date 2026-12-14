using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    //  US12 RapportDetaljer 

    public class RapportDetaljerModel : PageModel
    {
        private readonly IVagtRapportRepo _vagtRapportRepo;
        private readonly IFeedbackRepo _feedbackRepo; 
        private readonly IBrugerRepo _brugerRepo; 
        
        public RapportOversigt Rapport { get; set; }
        // US9 (feedback på rapport)
        public List<Feedback> FeedbackListe { get; set; } = new List<Feedback>();

        [BindProperty]
        public string NyFeedback { get; set; }

        public RapportDetaljerModel(IVagtRapportRepo vagtRapportRepo, IFeedbackRepo feedbackRepo, IBrugerRepo brugerRepo)
        {
        
            _vagtRapportRepo = vagtRapportRepo;
            _feedbackRepo = feedbackRepo;
            _brugerRepo = brugerRepo;
        }

        public IActionResult OnGet(int id)
        {
            // US12 (kun admin markerer rapport som læst)
            int? brugerId = HttpContext.Session.BrugerId();
            Bruger? bruger = brugerId == null ? null : _brugerRepo.GetById(brugerId.Value);
            if (bruger != null && bruger.ErLeder)
            {
                _vagtRapportRepo.MarkRapportSomLaest(id);
            }

            Rapport = _vagtRapportRepo.GetRapportOversigtById(id);

            if (Rapport == null)
            {
                return NotFound();
            }

            FeedbackListe = _feedbackRepo.GetByVagtRapportId(id);
            return Page();
        }
        
        //  US9 (kunde sender feedback)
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