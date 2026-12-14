using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly IBrugerRepo _brugerRepo;
        private readonly IVagtopgaveRepo _opgaveRepo;
        private readonly IMedarbejderRepo _medarbejderRepo;
        private IVagtbestillingRepo _bestillingRepo; // Repo til at bekræfte bestillinger (Ahmad Jakob Meshal)

        public DashboardModel(IBrugerRepo brugerRepo, IVagtopgaveRepo opgaveRepo, IMedarbejderRepo medarbejderRepo, IVagtbestillingRepo bestillingRepo)
        {
            _brugerRepo = brugerRepo;
            _opgaveRepo = opgaveRepo;
            _medarbejderRepo = medarbejderRepo;
            _bestillingRepo = bestillingRepo; // Gemmer repo'et til bestillinger
        }

        public Bruger Bruger { get; set; } = new();
        public AdminOverblik Overblik { get; set; } = null!;

        public IActionResult OnGet()
        {
            int? id = HttpContext.Session.BrugerId();
            Bruger? bruger = id == null ? null : _brugerRepo.GetById(id.Value);
            if (bruger == null) return RedirectToPage("/Login");
            if (!bruger.ErLeder) return RedirectToPage("/IngenAdgang");

            Bruger = bruger;
            Overblik = new AdminOverblik(_opgaveRepo.HentAlle(), _medarbejderRepo.HentAlle(), DateTime.Now);
            return Page();
        }

        // Udviklet af Ahmad Jakob Meshal
        public IActionResult OnPostBekraeft(int id) // Kører når administratoren trykker på Bekræft på overblikket
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            int? adminId = HttpContext.Session.BrugerId(); // Nummeret på administratoren der er logget ind
            if (adminId == null) // Hvis nummeret mangler i sessionen
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            bool ok = _bestillingRepo.Bekraeft(id, adminId.Value); // Bekræft bestillingen i databasen

            if (ok == true) // Hvis det lykkedes
            { // Start på if
                TempData["DashboardBesked"] = "Bestilling nr. " + id + " er bekræftet."; // Grøn besked
            } // Slut på if
            else // Hvis det ikke lykkedes
            { // Start på else
                TempData["DashboardFejl"] = "Bestilling nr. " + id + " kunne ikke bekræftes. Den afventer måske ikke længere."; // Rød besked
            } // Slut på else

            return Redirect("/Admin/Dashboard#bestillinger"); // Vis overblikket igen ved boksen med bestillinger
        } // Slut på metoden
    }
}
