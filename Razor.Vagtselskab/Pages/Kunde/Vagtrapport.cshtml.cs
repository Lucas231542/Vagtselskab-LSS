// Udviklet af Ahmad Jakob Meshal
// US8 (Vagt rapport): Som kunde vil jeg åbne vagtrapporten, så jeg kan se hvad der skete på vagten.
// US9 (Feedback): Som kunde vil jeg give feedback på medarbejderen, så LSS (admin) kan se den.
using Microsoft.AspNetCore.Mvc; // IActionResult og RedirectToPage
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages
using VagtLib; // Klasserne og repos

namespace Razor.Vagtselskab.Pages.Kunde // Navnerum for kundens sider
{ // Start på navnerummet
    public class VagtrapportModel : PageModel // Sidens model
    { // Start på klassen
        private readonly IRapportvisningRepo _rapportRepo; // Henter rapporten
        private readonly IBrugerRepo _brugerRepo; // Holdets bruger-repo (til at se om brugeren er kunde)
        private IFeedbackRepo _feedbackRepo; // US9: holdets feedback-repo

        public VagtrapportModel(IRapportvisningRepo rapportRepo, IBrugerRepo brugerRepo, IFeedbackRepo feedbackRepo) // Konstruktør
        { // Start på konstruktøren
            _rapportRepo = rapportRepo; // Gemmer rapport-repo
            _brugerRepo = brugerRepo; // Gemmer bruger-repo
            _feedbackRepo = feedbackRepo; // US9: gemmer feedback-repo
        } // Slut på konstruktøren

        public Rapportvisning? Rapport { get; set; } // Rapporten der vises (null hvis den ikke findes)
        public List<Feedback> FeedbackListe { get; set; } = new List<Feedback>(); // US9: feedback kunden allerede har sendt
        [BindProperty] public string NyFeedback { get; set; } = ""; // US9: teksten i feltet
        public string Fejl { get; set; } = ""; // US9: fejlbesked

        public IActionResult OnGet(int id) // Kører når kunden trykker på en rapport. id = rapportens nummer
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Givet at kunden er logget ind
            if (!HttpContext.Session.ErKunde(_brugerRepo)) return RedirectToPage("/IngenAdgang"); // Kun kunder må se siden

            Rapport = _rapportRepo.HentForKunde(id, HttpContext.Session.BrugerId()!.Value); // Kun hvis rapporten hører til kundens egen vagt
            if (Rapport == null) Response.StatusCode = 404; // Ikke fundet (eller en anden kundes rapport)
            else FeedbackListe = _feedbackRepo.GetByVagtRapportId(id); // US9: henter feedbacken til rapporten
            return Page(); // "Så vil de blive sendt til en side med den specifikke vagtrapport"
        } // Slut på metoden

        public IActionResult OnPost(int id) // US9: kører når kunden trykker på Send feedback
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Ikke logget ind
            if (!HttpContext.Session.ErKunde(_brugerRepo)) return RedirectToPage("/IngenAdgang"); // Ikke kunde

            int kundeId = HttpContext.Session.BrugerId()!.Value; // Kundens nummer
            Rapport = _rapportRepo.HentForKunde(id, kundeId); // Tjekker at rapporten er kundens egen
            if (Rapport == null) return RedirectToPage("/Kunde/MineVagter"); // Ikke kundens rapport

            if (string.IsNullOrWhiteSpace(NyFeedback)) Fejl = "Skriv din feedback, før du sender."; // Tomt felt
            else if (NyFeedback.Length > 1000) Fejl = "Feedback må højst være 1000 tegn."; // For lang

            if (Fejl != "") // Hvis der er en fejl
            { // Start på if
                FeedbackListe = _feedbackRepo.GetByVagtRapportId(id); // Henter listen igen
                return Page(); // Viser siden med fejlen
            } // Slut på if

            Feedback feedback = new Feedback(); // Ny feedback
            feedback.VagtRapportId = id; // Hvilken rapport
            feedback.BrugerId = kundeId; // Hvem der skrev den
            feedback.Tekst = NyFeedback.Trim(); // Teksten
            _feedbackRepo.Add(feedback); // Gemmer i databasen (holdets metode)

            TempData["FeedbackBesked"] = "Tak! Din feedback er sendt til LSS."; // Grøn besked
            return RedirectToPage(new { id = id }); // Viser siden igen
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
