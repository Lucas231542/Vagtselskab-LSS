using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab.Pages.Admin
{
    // Administratorens side: se og opret medarbejdere og kunder
    public class BrugereModel : PageModel
    {
        private readonly IBrugerRepo _brugerRepo;
        private readonly BrugerService _brugerService;

        public BrugereModel(IBrugerRepo brugerRepo, BrugerService brugerService)
        {
            _brugerRepo = brugerRepo;
            _brugerService = brugerService;
        }

        // Felterne i formularen. Rollen er ikke et frit felt, så ingen kan gøre sig selv til administrator.
        public class NyBruger
        {
            [EnumDataType(typeof(Brugertype), ErrorMessage = "Vælg medarbejder eller kunde.")]
            public Brugertype Type { get; set; }

            [Required(ErrorMessage = "Skriv et navn.")]
            [StringLength(50, ErrorMessage = "Navnet må højst være 50 tegn.")]
            public string Navn { get; set; } = "";

            [Required(ErrorMessage = "Skriv en e-mail.")]
            [EmailAddress(ErrorMessage = "E-mailen er ikke gyldig.")]
            [StringLength(255, ErrorMessage = "E-mailen er for lang.")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Skriv et telefonnummer.")]
            [RegularExpression(@"\+?[0-9 ]{8,19}", ErrorMessage = "Skriv mindst 8 cifre.")]
            public string Telefonnummer { get; set; } = "";

            [Required(ErrorMessage = "Skriv et brugernavn.")]
            [StringLength(50, ErrorMessage = "Brugernavnet må højst være 50 tegn.")]
            public string Brugernavn { get; set; } = "";

            [Required(ErrorMessage = "Skriv en adgangskode.")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Adgangskoden skal være mindst 8 tegn.")]
            public string Adgangskode { get; set; } = "";
        }

        [BindProperty] public NyBruger Ny { get; set; } = new();
        [BindProperty] public int SletId { get; set; }

        [TempData] public string? Besked { get; set; }

        public List<Bruger> Medarbejdere { get; set; } = new();
        public List<Bruger> Kunder { get; set; } = new();

        public IActionResult OnGet(Brugertype type = Brugertype.Medarbejder)
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator();
            if (afvis != null) return afvis;

            Ny.Type = type;
            HentLister();
            return Page();
        }

        public IActionResult OnPost()
        {
            IActionResult? afvis = AfvisHvisIkkeAdministrator();
            if (afvis != null) return afvis;

            if (ModelState.IsValid)
            {
                try
                {
                    Bruger bruger = _brugerService.Opret(new Bruger
                    {
                        Navn = Ny.Navn,
                        Email = Ny.Email,
                        Telefonnummer = Ny.Telefonnummer,
                        Brugernavn = Ny.Brugernavn,
                        Adgangskode = Ny.Adgangskode
                    }, Ny.Type, HttpContext.Session.BrugerId()!.Value);

                    Besked = $"{bruger.Navn} er oprettet som {(bruger.ErKunde ? "kunde" : "medarbejder")} med brugernavnet {bruger.Brugernavn}.";
                    return RedirectToPage(new { type = Ny.Type }); // Så F5 ikke opretter igen
                }
                catch (InvalidOperationException fejl)
                {
                    ModelState.AddModelError("Ny.Brugernavn", fejl.Message);
                }
            }

            HentLister();
            return Page();
        }

        //public IActionResult OnPostSlet(int id)
        //{

        //    IActionResult? afvis = AfvisHvisIkkeAdministrator();
        //    if (afvis != null) return afvis;
        //    if (_brugerRepo.GetById(id) == null)
        //    {
        //        ModelState.AddModelError("Slet", "Bruger findes ikke.");
        //        HentLister();
        //        return Page();
        //    }
        //    Bruger bruger = _brugerRepo.GetById(id)!;
        //    _brugerRepo.Delete(id);
        //    Besked = $"{bruger.Navn} er slettet fra systemet.";

        //    return RedirectToPage();
        //}

       //public IActionResult OnPostUpdate(int id)
       //{
       //     IActionResult? afvis = AfvisHvisIkkeAdministrator();
       //     if (afvis != null) return afvis;
       //     if (_brugerRepo.GetById(id) == null)
       //     {
       //         ModelState.AddModelError("Update", "Bruger findes ikke.");
       //         HentLister();
       //         return Page();
       //     }
       //     Bruger bruger = _brugerRepo.GetById(id)!;
       //     Besked = $"{bruger.Navn} oplysninger er opdateret";
       //     _brugerRepo.Update(bruger);

       //     return RedirectToPage();

       // }


        private void HentLister()
        {
            List<Bruger> alle = _brugerRepo.GetAll().OrderBy(b => b.Navn).ToList();
            Medarbejdere = alle.Where(b => b.ErMedarbejder).ToList();
            Kunder = alle.Where(b => b.ErKunde).ToList();
        }

        private IActionResult? AfvisHvisIkkeAdministrator()
        {
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login");
            if (!HttpContext.Session.ErAdministrator()) return RedirectToPage("/IngenAdgang");
            return null;
        }
    }
}
