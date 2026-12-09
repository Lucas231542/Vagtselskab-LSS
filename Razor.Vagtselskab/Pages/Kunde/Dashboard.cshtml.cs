using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages.Kunde
{
    public class DashboardModel : PageModel
    {
        private readonly IBrugerRepo _brugerRepo;
        private readonly IVagtopgaveRepo _opgaveRepo;

        public DashboardModel(IBrugerRepo brugerRepo, IVagtopgaveRepo opgaveRepo)
        {
            _brugerRepo = brugerRepo;
            _opgaveRepo = opgaveRepo;
        }

        public Bruger Bruger { get; set; } = new();
        public KundeOverblik Overblik { get; set; } = null!;

        public IActionResult OnGet()
        {
            int? id = HttpContext.Session.BrugerId();
            Bruger? bruger = id == null ? null : _brugerRepo.GetById(id.Value);
            if (bruger == null) return RedirectToPage("/Login");
            if (!bruger.ErKunde) return RedirectToPage("/IngenAdgang");

            Bruger = bruger;
            Overblik = new KundeOverblik(_opgaveRepo.HentForKunde(bruger.BrugerId), DateTime.Now);
            return Page();
        }
    }
}
