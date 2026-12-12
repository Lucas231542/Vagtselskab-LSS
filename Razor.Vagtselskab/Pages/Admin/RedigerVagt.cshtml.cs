// Udviklet af Ahmad Jakob Meshal
// US20 (Rediger vagtopgave): Som administrator vil jeg kunne redigere en vagtopgave,
// så jeg kan rette oplysninger, hvis noget ændrer sig.
using Microsoft.AspNetCore.Mvc; // Bruges til IActionResult og BindProperty
using Microsoft.AspNetCore.Mvc.RazorPages; // Bruges til PageModel
using VagtLib; // Her ligger Vagt og IVagtRepo

namespace Razor.Vagtselskab.Pages.Admin // Navnerum for administratorens sider
{ // Start på navnerummet
    public class RedigerVagtModel : PageModel // Modellen til siden Rediger vagt
    { // Start på klassen
        private IVagtRepo _vagtRepo; // Repo som henter og gemmer vagten

        public RedigerVagtModel(IVagtRepo vagtRepo) // Konstruktør, repo'et kommer fra Program.cs
        { // Start på konstruktøren
            _vagtRepo = vagtRepo; // Gemmer repo'et i en variabel
        } // Slut på konstruktøren

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public string Virksomhed { get; set; } = ""; // Kundens virksomhed

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public string Adresse { get; set; } = ""; // Hvor vagten foregår

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public DateTime StartTid { get; set; } // Hvornår vagten starter

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public DateTime SlutTid { get; set; } // Hvornår vagten slutter

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public string KundensOpgaveBeskrivelse { get; set; } = ""; // Hvad kunden vil have lavet

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public string LSSBeskrivelse { get; set; } = ""; // LSS' egen beskrivelse af opgaven

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public string Krav { get; set; } = ""; // Krav til medarbejderne

        [BindProperty] // Feltet bliver udfyldt fra formularen
        public int AntalMedarbejder { get; set; } // Hvor mange vagter der skal bruges

        public int VagtId { get; set; } // Nummeret på vagten der bliver redigeret

        public List<string> Fejl { get; set; } = new List<string>(); // Liste med fejlbeskeder der vises på siden

        public IActionResult OnGet(int id) // Kører når siden bliver åbnet, fx /Admin/RedigerVagt/3
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            Vagt vagt = _vagtRepo.GetById(id); // Hent vagten fra databasen
            if (vagt == null) // Hvis vagten ikke findes
            { // Start på if
                return NotFound(); // Vis "ikke fundet"
            } // Slut på if

            VagtId = vagt.VagtId; // Husk nummeret på vagten
            Virksomhed = vagt.Virksomhed; // Fyld virksomhed ud i formularen
            Adresse = vagt.Adresse; // Fyld adresse ud i formularen
            StartTid = vagt.StartTid; // Fyld starttid ud i formularen
            SlutTid = vagt.SlutTid; // Fyld sluttid ud i formularen
            KundensOpgaveBeskrivelse = vagt.KundensOpgaveBeskrivelse; // Fyld kundens beskrivelse ud
            LSSBeskrivelse = vagt.LSSBeskrivelse; // Fyld LSS' beskrivelse ud
            Krav = vagt.Krav; // Fyld krav ud i formularen
            AntalMedarbejder = vagt.AntalMedarbejder; // Fyld antal medarbejdere ud
            return Page(); // Vis siden
        } // Slut på metoden

        public IActionResult OnPost(int id) // Kører når administratoren trykker på Gem
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            VagtId = id; // Husk nummeret på vagten

            Vagt vagt = _vagtRepo.GetById(id); // Hent vagten fra databasen
            if (vagt == null) // Hvis vagten ikke findes længere
            { // Start på if
                return NotFound(); // Vis "ikke fundet"
            } // Slut på if

            if (string.IsNullOrWhiteSpace(Virksomhed)) // Tjek om virksomhed er tom
            { // Start på if
                Fejl.Add("Du skal skrive en virksomhed."); // Tilføj en fejlbesked
            } // Slut på if
            else if (Virksomhed.Length > 50) // Tjek om virksomhed er for lang
            { // Start på else if
                Fejl.Add("Virksomhed må højst være 50 tegn."); // Tilføj en fejlbesked
            } // Slut på else if

            if (string.IsNullOrWhiteSpace(Adresse)) // Tjek om adresse er tom
            { // Start på if
                Fejl.Add("Du skal skrive en adresse."); // Tilføj en fejlbesked
            } // Slut på if
            else if (Adresse.Length > 50) // Tjek om adresse er for lang
            { // Start på else if
                Fejl.Add("Adresse må højst være 50 tegn."); // Tilføj en fejlbesked
            } // Slut på else if

            if (StartTid == DateTime.MinValue) // Tjek om starttid mangler
            { // Start på if
                Fejl.Add("Du skal vælge en starttid."); // Tilføj en fejlbesked
            } // Slut på if

            if (SlutTid == DateTime.MinValue) // Tjek om sluttid mangler
            { // Start på if
                Fejl.Add("Du skal vælge en sluttid."); // Tilføj en fejlbesked
            } // Slut på if
            else if (SlutTid <= StartTid) // Tjek om sluttid ligger før starttid
            { // Start på else if
                Fejl.Add("Sluttid skal være efter starttid."); // Tilføj en fejlbesked
            } // Slut på else if

            if (string.IsNullOrWhiteSpace(KundensOpgaveBeskrivelse)) // Tjek om kundens beskrivelse er tom
            { // Start på if
                Fejl.Add("Du skal skrive kundens opgavebeskrivelse."); // Tilføj en fejlbesked
            } // Slut på if
            else if (KundensOpgaveBeskrivelse.Length > 100) // Tjek om beskrivelsen er for lang
            { // Start på else if
                Fejl.Add("Kundens opgavebeskrivelse må højst være 100 tegn."); // Tilføj en fejlbesked
            } // Slut på else if

            if (string.IsNullOrWhiteSpace(LSSBeskrivelse)) // Tjek om LSS-beskrivelsen er tom
            { // Start på if
                Fejl.Add("Du skal skrive LSS' beskrivelse."); // Tilføj en fejlbesked
            } // Slut på if
            else if (LSSBeskrivelse.Length > 100) // Tjek om beskrivelsen er for lang
            { // Start på else if
                Fejl.Add("LSS' beskrivelse må højst være 100 tegn."); // Tilføj en fejlbesked
            } // Slut på else if

            if (string.IsNullOrWhiteSpace(Krav)) // Tjek om krav er tom
            { // Start på if
                Fejl.Add("Du skal skrive krav til medarbejderne."); // Tilføj en fejlbesked
            } // Slut på if
            else if (Krav.Length > 100) // Tjek om krav er for lang
            { // Start på else if
                Fejl.Add("Krav må højst være 100 tegn."); // Tilføj en fejlbesked
            } // Slut på else if

            if (AntalMedarbejder < 1) // Tjek om antal medarbejdere er under 1
            { // Start på if
                Fejl.Add("Der skal være mindst 1 medarbejder."); // Tilføj en fejlbesked
            } // Slut på if

            if (Fejl.Count > 0) // Hvis der er fundet fejl
            { // Start på if
                return Page(); // Vis siden igen med fejlbeskederne (intet bliver gemt)
            } // Slut på if

            vagt.Dato = StartTid.Date; // Datoen er dagen hvor vagten starter
            vagt.StartTid = StartTid; // Sæt ny starttid
            vagt.SlutTid = SlutTid; // Sæt ny sluttid
            vagt.Virksomhed = Virksomhed.Trim(); // Sæt ny virksomhed
            vagt.Adresse = Adresse.Trim(); // Sæt ny adresse
            vagt.KundensOpgaveBeskrivelse = KundensOpgaveBeskrivelse.Trim(); // Sæt ny kundebeskrivelse
            vagt.LSSBeskrivelse = LSSBeskrivelse.Trim(); // Sæt ny LSS-beskrivelse
            vagt.Krav = Krav.Trim(); // Sæt nye krav
            vagt.AntalMedarbejder = AntalMedarbejder; // Sæt nyt antal medarbejdere

            _vagtRepo.Update(vagt); // Gem ændringerne i databasen

            TempData["Besked"] = "Ændringerne er gemt."; // Grøn besked på vagtens side
            TempData["BeskedOk"] = true; // Beskeden skal være grøn
            return RedirectToPage("/Admin/Vagt", new { id = id }); // Gå tilbage til vagtens side
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
