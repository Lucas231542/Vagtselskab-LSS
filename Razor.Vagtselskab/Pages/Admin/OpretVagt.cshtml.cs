// Udviklet af Ahmad Jakob Meshal
// US18 (Opret vagtopgave): Som administrator vil jeg oprette en vagtopgave for en kunde og sætte en medarbejder på,
// så kunden kan se vagten og hvem der kommer.
using Microsoft.AspNetCore.Mvc; // Bruges til IActionResult og BindProperty
using Microsoft.AspNetCore.Mvc.RazorPages; // Bruges til PageModel
using VagtLib; // Her ligger Vagt og repos

namespace Razor.Vagtselskab.Pages.Admin // Navnerum for administratorens sider
{ // Start på navnerummet
    public class OpretVagtModel : PageModel // Modellen til siden Opret vagt
    { // Start på klassen
        private IVagtbestillingRepo _bestillingRepo; // Laver bestillingen og vagten
        private IBrugerRepo _brugerRepo; // Henter kunderne
        private IMedarbejderRepo _medarbejderRepo; // Henter medarbejderne
        private IVagtopgaveRepo _opgaveRepo; // Finder den nye vagt
        private TildelingService _tildelingService; // Sætter medarbejderen på (samme regler som US2)

        public OpretVagtModel(IVagtbestillingRepo bestillingRepo, IBrugerRepo brugerRepo, IMedarbejderRepo medarbejderRepo, IVagtopgaveRepo opgaveRepo, TildelingService tildelingService) // Konstruktør, det hele kommer fra Program.cs
        { // Start på konstruktøren
            _bestillingRepo = bestillingRepo; // Gemmer bestillings-repo
            _brugerRepo = brugerRepo; // Gemmer bruger-repo
            _medarbejderRepo = medarbejderRepo; // Gemmer medarbejder-repo
            _opgaveRepo = opgaveRepo; // Gemmer opgave-repo
            _tildelingService = tildelingService; // Gemmer servicen
        } // Slut på konstruktøren

        [BindProperty] public int KundeId { get; set; } // Den valgte kunde
        [BindProperty] public int MedarbejderId { get; set; } // Den valgte medarbejder (0 = ingen endnu)
        [BindProperty] public string Adresse { get; set; } = ""; // Hvor vagten foregår
        [BindProperty] public DateTime StartTid { get; set; } // Hvornår vagten starter
        [BindProperty] public DateTime SlutTid { get; set; } // Hvornår vagten slutter
        [BindProperty] public string KundensOpgaveBeskrivelse { get; set; } = ""; // Hvad kunden vil have lavet
        [BindProperty] public string LSSBeskrivelse { get; set; } = ""; // LSS' egen beskrivelse af opgaven
        [BindProperty] public string Krav { get; set; } = ""; // Krav til medarbejderne
        [BindProperty] public int AntalMedarbejder { get; set; } = 1; // Hvor mange vagter der skal bruges

        public List<Bruger> Kunder { get; set; } = new List<Bruger>(); // Kunderne i listen
        public List<Medarbejder> Medarbejdere { get; set; } = new List<Medarbejder>(); // Medarbejderne i listen
        public List<string> Fejl { get; set; } = new List<string>(); // Liste med fejlbeskeder der vises på siden

        private void HentLister() // Hjælpemetode: fylder de to lister
        { // Start på metoden
            Kunder = _brugerRepo.GetAll().Where(b => b.ErKunde && !b.Arkiveret).OrderBy(b => b.Navn).ToList(); // Kun aktive kunder
            Medarbejdere = _medarbejderRepo.HentAlle(); // Kun aktive medarbejdere
        } // Slut på metoden

        public IActionResult OnGet() // Kører når siden bliver åbnet
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke administrator

            StartTid = DateTime.Today.AddDays(1).AddHours(18); // Forslag til starttid: i morgen kl. 18
            SlutTid = DateTime.Today.AddDays(1).AddHours(23); // Forslag til sluttid: i morgen kl. 23
            HentLister(); // Fylder listerne
            return Page(); // Vis siden
        } // Slut på metoden

        public IActionResult OnPost() // Kører når administratoren trykker på Opret
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke administrator
            HentLister(); // Fylder listerne (bruges også hvis siden vises igen)

            Bruger? kunde = Kunder.FirstOrDefault(k => k.BrugerId == KundeId); // Finder den valgte kunde
            if (kunde == null) Fejl.Add("Vælg en kunde."); // Ingen kunde valgt

            if (string.IsNullOrWhiteSpace(Adresse)) Fejl.Add("Du skal skrive en adresse."); // Tom adresse
            else if (Adresse.Length > 50) Fejl.Add("Adresse må højst være 50 tegn."); // For lang

            if (SlutTid <= StartTid) Fejl.Add("Sluttid skal være efter starttid."); // Forkert rækkefølge

            if (string.IsNullOrWhiteSpace(KundensOpgaveBeskrivelse)) Fejl.Add("Du skal skrive kundens opgavebeskrivelse."); // Tom
            else if (KundensOpgaveBeskrivelse.Length > 100) Fejl.Add("Kundens opgavebeskrivelse må højst være 100 tegn."); // For lang

            if (string.IsNullOrWhiteSpace(LSSBeskrivelse)) Fejl.Add("Du skal skrive LSS' beskrivelse."); // Tom
            else if (LSSBeskrivelse.Length > 100) Fejl.Add("LSS' beskrivelse må højst være 100 tegn."); // For lang

            if (string.IsNullOrWhiteSpace(Krav)) Fejl.Add("Du skal skrive krav til medarbejderne."); // Tom
            else if (Krav.Length > 100) Fejl.Add("Krav må højst være 100 tegn."); // For lang

            if (AntalMedarbejder < 1 || AntalMedarbejder > 50) Fejl.Add("Antal medarbejdere skal være mellem 1 og 50."); // Forkert antal

            if (Fejl.Count > 0) // Hvis der er fundet fejl
            { // Start på if
                return Page(); // Vis siden igen med fejlbeskederne
            } // Slut på if

            Vagt vagt = new Vagt(); // Lav en ny tom vagt
            vagt.Dato = StartTid.Date; // Datoen er dagen hvor vagten starter
            vagt.StartTid = StartTid; // Sæt starttid
            vagt.SlutTid = SlutTid; // Sæt sluttid
            vagt.Virksomhed = kunde!.Navn; // Virksomheden er kundens navn
            vagt.Adresse = Adresse.Trim(); // Sæt adresse
            vagt.KundensOpgaveBeskrivelse = KundensOpgaveBeskrivelse.Trim(); // Sæt kundens beskrivelse
            vagt.LSSBeskrivelse = LSSBeskrivelse.Trim(); // Sæt LSS' beskrivelse
            vagt.Krav = Krav.Trim(); // Sæt krav
            vagt.AntalMedarbejder = AntalMedarbejder; // Sæt antal medarbejdere

            int adminId = HttpContext.Session.BrugerId()!.Value; // Administratoren der er logget ind
            int bestillingId = _bestillingRepo.OpretForKunde(kunde.BrugerId, vagt); // Laver bestillingen og vagten for kunden
            _bestillingRepo.Bekraeft(bestillingId, adminId); // LSS har selv oprettet den, så den er bekræftet med det samme

            string besked = "Vagtopgaven for " + kunde.Navn + " er oprettet, og kunden kan se den."; // Grøn besked
            if (MedarbejderId > 0) // Hvis der er valgt en medarbejder
            { // Start på if
                Vagtopgave? ny = _opgaveRepo.HentForKunde(kunde.BrugerId).FirstOrDefault(o => o.Vagtbestilling != null && o.Vagtbestilling.Id == bestillingId); // Finder den nye vagt
                if (ny != null) // Hvis den blev fundet
                { // Start på if
                    TildelingResultat resultat = _tildelingService.TildelMedarbejder(ny.Id, MedarbejderId, adminId); // Samme regler som US2 (ledig, ikke ferie osv.)
                    besked = besked + " " + resultat.Besked; // Fortæller om tildelingen lykkedes
                } // Slut på if
            } // Slut på if

            TempData["Besked"] = besked; // Besked der vises på listen
            return RedirectToPage("/Admin/Vagter"); // Gå tilbage til listen over alle vagter
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
