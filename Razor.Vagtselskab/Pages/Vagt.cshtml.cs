
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Razor.Vagtselskab.Repositories;
using VagtLib;

namespace Razor.Vagtselskab.Pages
{
    public class VagtModel : PageModel
    {
        private readonly VagtRepo _vagtRepo;

        public VagtModel(VagtRepo vagtRepo)
        {
            _vagtRepo = vagtRepo;
        }
        public IActionResult OnGet() // Rettet af Ahmad Jakob Meshal: kun administratoren må åbne siden
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            Error = null;
            return Page(); // Viser siden
        }

        // Tilføjet af Ahmad Jakob Meshal: samme tjek som på de andre administrator-sider
        private IActionResult? AfvisHvisIkkeAdministrator()
        {
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke administrator
            return null; // Alt er i orden
        }
        public string Error { get; set; }

        [BindProperty]
        public int Id { get; set; }
        [BindProperty]
        public Vagt Vagt { get; set; }

        // Opret vagt
        public IActionResult OnPostOpret()
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            Vagt.Dato = Vagt.StartTid.Date;
            _vagtRepo.Add(Vagt);

            return RedirectToPage();
        }

        // Rediger vagt
        public IActionResult OnPostRediger()
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            Vagt.Dato = Vagt.StartTid.Date;
            var eksisterendeVagt = _vagtRepo.GetById(Vagt.VagtId);

            if (eksisterendeVagt == null)
            {
                return NotFound();
            }

           eksisterendeVagt.Virksomhed = Vagt.Virksomhed;
            eksisterendeVagt.Dato = Vagt.Dato;
            eksisterendeVagt.StartTid = Vagt.StartTid;
            eksisterendeVagt.SlutTid = Vagt.SlutTid;
            eksisterendeVagt.Adresse = Vagt.Adresse;
            eksisterendeVagt.KundensOpgaveBeskrivelse = Vagt.KundensOpgaveBeskrivelse;
            eksisterendeVagt.LSSBeskrivelse = Vagt.LSSBeskrivelse;
            eksisterendeVagt.Krav = Vagt.Krav;
            eksisterendeVagt.AntalMedarbejder = Vagt.AntalMedarbejder;
            _vagtRepo.Update(eksisterendeVagt);

            return RedirectToPage();
        }

        // Slet vagt
        public IActionResult OnPostSlet()
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            var vagt = _vagtRepo.GetById(Id);

            if (vagt == null)
            {
                Error = "Vagt Id findes ikke";
            }

            try { _vagtRepo.Delete(Id); }catch (Exception)
            {
                Error = "Man kan ikke slette den";
            }


            return Page();
        }
    }
}
