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

        public DashboardModel(IBrugerRepo brugerRepo, IVagtopgaveRepo opgaveRepo, IMedarbejderRepo medarbejderRepo)
        {
            _brugerRepo = brugerRepo;
            _opgaveRepo = opgaveRepo;
            _medarbejderRepo = medarbejderRepo;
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
    }
}
