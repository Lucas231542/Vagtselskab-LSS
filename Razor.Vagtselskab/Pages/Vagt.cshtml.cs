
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
        public IActionResult OnGet() // Rettet af Ahmad Jakob Meshal: kun kunder og administratorer må åbne siden
        {
            IActionResult? afvis = AfvisHvisIkkeKundeEllerAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            Error = null;
            return Page(); // Viser siden
        }

        // Tilføjet af Ahmad Jakob Meshal (US4-US6): kunden skal kunne oprette, rette og slette vagter
        private IActionResult? AfvisHvisIkkeKundeEllerAdministrator()
        {
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            bool erKunde = HttpContext.Session.GetString("ErKunde") == "True"; // Er brugeren kunde? (gemt ved login)
            if (erKunde == false && HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Hverken kunde eller administrator
            return null; // Alt er i orden
        }
        // Tilføjet af Ahmad Jakob Meshal (US4 og US6): fejlbeskeder til Opret og Rediger
        public List<string> Fejl { get; set; } = new List<string>();

        private void FindFejl() // Tjekker felterne, før vagten bliver gemt
        {
            TjekTekst(Vagt.Virksomhed, "Virksomhed", 50); // Højst 50 tegn i databasen
            TjekTekst(Vagt.Adresse, "Adresse", 50); // Højst 50 tegn i databasen
            TjekTekst(Vagt.KundensOpgaveBeskrivelse, "Kundens opgavebeskrivelse", 100); // Højst 100 tegn i databasen
            TjekTekst(Vagt.LSSBeskrivelse, "LSS beskrivelse", 100); // Højst 100 tegn i databasen
            TjekTekst(Vagt.Krav, "Krav", 100); // Højst 100 tegn i databasen
            if (Vagt.StartTid.Year < 2000) Fejl.Add("Vælg en starttid."); // Starttid mangler eller er forkert
            if (Vagt.SlutTid <= Vagt.StartTid) Fejl.Add("Sluttid skal være efter starttid."); // Sluttid mangler eller er for tidlig
            if (Vagt.AntalMedarbejder < 1) Fejl.Add("Der skal være mindst 1 medarbejder."); // Antal er for lavt
        }

        private void TjekTekst(string? tekst, string navn, int max) // Tjekker ét tekstfelt
        {
            if (string.IsNullOrWhiteSpace(tekst)) Fejl.Add(navn + " skal udfyldes."); // Feltet er tomt
            else if (tekst.Length > max) Fejl.Add(navn + " må højst være " + max + " tegn."); // Teksten er for lang
        }

        public string Error { get; set; }

        [BindProperty]
        public int Id { get; set; }
        [BindProperty]
        public Vagt Vagt { get; set; }

        // Opret vagt
        public IActionResult OnPostOpret()
        {
            IActionResult? afvis = AfvisHvisIkkeKundeEllerAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            FindFejl(); // Tjekker felterne (Ahmad Jakob Meshal)
            if (Fejl.Count > 0) return Page(); // Viser fejlene, og intet bliver gemt
            Vagt.Dato = Vagt.StartTid.Date;
            _vagtRepo.Add(Vagt);

            return RedirectToPage();
        }

        // Rediger vagt
        public IActionResult OnPostRediger()
        {
            IActionResult? afvis = AfvisHvisIkkeKundeEllerAdministrator(); // Tjekker login og rolle
            if (afvis != null) return afvis; // Andre bliver sendt væk
            FindFejl(); // Tjekker felterne (Ahmad Jakob Meshal)
            if (Fejl.Count > 0) return Page(); // Viser fejlene, og intet bliver gemt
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
            IActionResult? afvis = AfvisHvisIkkeKundeEllerAdministrator(); // Tjekker login og rolle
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
