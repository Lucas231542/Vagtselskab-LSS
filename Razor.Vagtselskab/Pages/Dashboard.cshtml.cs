using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    // Finder det rigtige dashboard ud fra brugerens rolle. Bruges efter login og i menuen.
    public class DashboardModel : PageModel
    {
        private readonly IBrugerRepo _brugerRepo;

        public DashboardModel(IBrugerRepo brugerRepo)
        {
            _brugerRepo = brugerRepo;
        }

        public IActionResult OnGet()
        {
            int? id = HttpContext.Session.BrugerId();
            Bruger? bruger = id == null ? null : _brugerRepo.GetById(id.Value);
            if (bruger == null) return RedirectToPage("/Login");

            if (bruger.ErLeder) return RedirectToPage("/Admin/Dashboard");
            if (bruger.ErMedarbejder) return RedirectToPage("/Ansat/Dashboard");
            if (bruger.ErKunde) return RedirectToPage("/Kunde/Dashboard");
            return RedirectToPage("/IngenAdgang");
        }
    }
}
