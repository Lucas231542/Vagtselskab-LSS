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
            // Tilføjet af Ahmad Jakob Meshal (US8/US11): kun admin må åbne siden. Kunden har sin egen side (Kunde/Vagtrapport).
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke admin

            // US12 (kun admin markerer rapport som læst)
            _vagtRapportRepo.MarkRapportSomLaest(id);

            Rapport = _vagtRapportRepo.GetRapportOversigtById(id);

            if (Rapport == null)
            {
                return NotFound();
            }

            FeedbackListe = _feedbackRepo.GetByVagtRapportId(id);
            return Page();
        }

        // Tilføjet af Ahmad Jakob Meshal: US8 (admin godkender rapporten og sender den til kunden)
        public IActionResult OnPostGodkend(int id)
        {
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Kun admin må godkende
            _vagtRapportRepo.GodkendRapport(id); // Sætter tidspunktet for godkendelsen
            TempData["RapportBesked"] = "Rapporten er godkendt. Kunden kan nu se den under Mine vagter."; // Grøn besked
            return RedirectToPage(new { id = id }); // Viser siden igen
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
