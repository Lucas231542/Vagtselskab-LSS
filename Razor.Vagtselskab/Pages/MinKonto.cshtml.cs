// Udviklet af Ahmad Jakob Meshal
// US13 (Min konto): Som bruger vil jeg kunne rette mine egne oplysninger og skifte min adgangskode,
// så mine oplysninger altid er rigtige.
using Microsoft.AspNetCore.Mvc; // Bruges til IActionResult og BindProperty
using Microsoft.AspNetCore.Mvc.RazorPages; // Bruges til PageModel
using VagtLib; // Her ligger Bruger og IBrugerRepo

namespace Razor.Vagtselskab.Pages // Navnerum for siderne
{ // Start på navnerummet
    public class MinKontoModel : PageModel // Modellen til siden Min konto
    { // Start på klassen
        private IBrugerRepo _brugerRepo; // Holdets bruger-repo

        public MinKontoModel(IBrugerRepo brugerRepo) // Konstruktør, repo'et kommer fra Program.cs
        { // Start på konstruktøren
            _brugerRepo = brugerRepo; // Gemmer repo'et
        } // Slut på konstruktøren

        [BindProperty] public string Navn { get; set; } = ""; // Navn
        [BindProperty] public string Email { get; set; } = ""; // E-mail
        [BindProperty] public string Telefonnummer { get; set; } = ""; // Telefon
        [BindProperty] public string NuvaerendeKode { get; set; } = ""; // Den gamle adgangskode (kun når man skifter)
        [BindProperty] public string NyKode { get; set; } = ""; // Den nye adgangskode
        [BindProperty] public string GentagKode { get; set; } = ""; // Den nye adgangskode igen

        public string Brugernavn { get; set; } = ""; // Vises, men kan ikke rettes
        public string Rolle { get; set; } = ""; // Admin, medarbejder eller kunde
        public List<string> Fejl { get; set; } = new List<string>(); // Fejlbeskeder

        private void VisBruger(Bruger bruger) // Hjælpemetode: viser brugernavn og rolle
        { // Start på metoden
            Brugernavn = bruger.Brugernavn; // Brugernavnet
            if (bruger.ErLeder) Rolle = "Administrator"; // Admin
            else if (bruger.ErMedarbejder) Rolle = "Medarbejder"; // Medarbejder
            else Rolle = "Kunde"; // Kunde
        } // Slut på metoden

        public IActionResult OnGet() // Kører når siden åbnes
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            Bruger? bruger = _brugerRepo.GetById(HttpContext.Session.BrugerId()!.Value); // Henter brugeren der er logget ind
            if (bruger == null) return RedirectToPage("/Login"); // Brugeren findes ikke mere

            VisBruger(bruger); // Brugernavn og rolle
            Navn = bruger.Navn; // Fylder felterne ud
            Email = bruger.Email; // E-mail
            Telefonnummer = bruger.Telefonnummer; // Telefon
            return Page(); // Viser siden
        } // Slut på metoden

        public IActionResult OnPost() // Kører når brugeren trykker på Gem
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            Bruger? bruger = _brugerRepo.GetById(HttpContext.Session.BrugerId()!.Value); // Henter brugeren igen
            if (bruger == null) return RedirectToPage("/Login"); // Brugeren findes ikke mere
            VisBruger(bruger); // Brugernavn og rolle

            Navn = (Navn ?? "").Trim(); // Fjerner mellemrum
            Email = (Email ?? "").Trim(); // Fjerner mellemrum
            Telefonnummer = (Telefonnummer ?? "").Trim(); // Fjerner mellemrum

            if (Navn == "") Fejl.Add("Skriv dit navn."); // Navn mangler
            if (Email.Contains("@") == false) Fejl.Add("Skriv en rigtig e-mail."); // E-mail uden @
            if (Telefonnummer.Length != 8 || Telefonnummer.All(char.IsDigit) == false) Fejl.Add("Telefonnummeret skal være 8 cifre."); // Forkert telefon

            bool skifterKode = string.IsNullOrEmpty(NyKode) == false; // Har brugeren skrevet en ny kode?
            if (skifterKode) // Kun hvis koden skal skiftes
            { // Start på if
                if (NuvaerendeKode != bruger.Adgangskode) Fejl.Add("Din nuværende adgangskode er forkert."); // Forkert gammel kode
                if (NyKode.Length < 4) Fejl.Add("Den nye adgangskode skal være mindst 4 tegn."); // For kort
                if (NyKode != GentagKode) Fejl.Add("De to nye adgangskoder er ikke ens."); // Ikke ens
            } // Slut på if

            if (Fejl.Count > 0) // Hvis der er fejl
            { // Start på if
                return Page(); // Viser siden igen med fejlene
            } // Slut på if

            bruger.Navn = Navn; // Nyt navn
            bruger.Email = Email; // Ny e-mail
            bruger.Telefonnummer = Telefonnummer; // Nyt telefonnummer
            if (skifterKode) bruger.Adgangskode = NyKode; // Ny kode, kun hvis den skal skiftes
            _brugerRepo.Update(bruger); // Gemmer med holdets metode (rollen ændres ikke)

            TempData["KontoBesked"] = skifterKode ? "Dine oplysninger og din nye adgangskode er gemt." : "Dine oplysninger er gemt."; // Grøn besked
            return RedirectToPage(); // Viser siden igen
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
