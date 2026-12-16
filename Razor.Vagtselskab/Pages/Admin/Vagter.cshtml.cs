// Udviklet af Ahmad Jakob Meshal
// US1 (Liste vagter): Som administrator vil jeg se en liste over alle vagter, så jeg har et overblik.
// US19 (Arkiver vagtopgave): Som administrator vil jeg kunne arkivere en vagtopgave, så den forsvinder fra listen uden at data går tabt.
// US22 (Uge og dag): Som administrator vil jeg kunne se vagterne for én uge eller én dag.
// US23 (Sortering): Som administrator vil jeg kunne sortere listen.
using Microsoft.AspNetCore.Mvc; // IActionResult og RedirectToPage
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages
using VagtLib; // Klasserne og repos

namespace Razor.Vagtselskab.Pages.Admin // Navnerum for administratorens sider
{ // Start på navnerummet
    public class VagterModel : PageModel // Sidens model
    { // Start på klassen
        private readonly IVagtopgaveRepo _opgaveRepo; // Henter vagtopgaverne

        public VagterModel(IVagtopgaveRepo opgaveRepo) // Konstruktør: repo'et kommer fra Program.cs
        { // Start på konstruktøren
            _opgaveRepo = opgaveRepo; // Gemmer repo'et
        } // Slut på konstruktøren

        public List<Vagtopgave> Vagtopgaver { get; set; } = new(); // Listen som siden viser
        public int AntalManglerBemanding { get; set; } // Hvor mange kommende vagter der mangler folk

        [BindProperty(SupportsGet = true)] public string Visning { get; set; } = "alle"; // US22: "alle", "uge", "dag" eller "arkiv"
        [BindProperty(SupportsGet = true)] public DateTime? Dato { get; set; } // US22: hvilken dag/uge der vises
        [BindProperty(SupportsGet = true)] public string Sorter { get; set; } = "kommende"; // US23: "afsluttet", "mangler" eller "kommende"

        public DateTime Fra { get; set; } // US22: første dag der vises
        public DateTime Til { get; set; } // US22: sidste dag der vises

        public IActionResult OnGet() // Kører når administratoren åbner vagt-siden
        { // Start på metoden
            if (!HttpContext.Session.ErLoggetInd()) return RedirectToPage("/Login"); // Givet at administratoren er logget ind
            if (!HttpContext.Session.ErAdministrator()) return RedirectToPage("/IngenAdgang"); // Kun administratorer må se siden

            if (Visning == "arkiv") Vagtopgaver = _opgaveRepo.HentArkiverede(); // US19: de arkiverede
            else Vagtopgaver = _opgaveRepo.HentAlle(); // Så skal systemet vise en liste af alle vagter

            AntalManglerBemanding = Vagtopgaver.Count(o => !o.ErAfsluttet && !o.ErFuldtBemandet()); // Tæller kommende vagter der mangler folk

            // US22: uge eller dag
            DateTime dag = Dato ?? DateTime.Today; // Dagen vi tager udgangspunkt i (i dag hvis intet er valgt)
            if (Visning == "uge") // Én uge
            { // Start på if
                int dageFraMandag = ((int)dag.DayOfWeek + 6) % 7; // Mandag = 0, søndag = 6
                Fra = dag.Date.AddDays(-dageFraMandag); // Ugens mandag
                Til = Fra.AddDays(6); // Ugens søndag
                Vagtopgaver = Vagtopgaver.Where(o => o.Dato >= Fra && o.Dato <= Til).ToList(); // Kun vagter i ugen
            } // Slut på if
            else if (Visning == "dag") // Én dag
            { // Start på else if
                Fra = dag.Date; // Dagen
                Til = dag.Date; // Samme dag
                Vagtopgaver = Vagtopgaver.Where(o => o.Dato == Fra).ToList(); // Kun vagter den dag
            } // Slut på else if

            // US23: sortering - den valgte gruppe står øverst, og resten kommer bagefter
            if (Sorter == "afsluttet") // Afsluttede vagter øverst
            { // Start på if
                Vagtopgaver = Vagtopgaver.OrderByDescending(o => o.ErAfsluttet).ThenBy(o => o.Starttid).ToList(); // Afsluttede først, derefter efter dato
            } // Slut på if
            else if (Sorter == "mangler") // Vagter der mangler bemanding øverst
            { // Start på else if
                Vagtopgaver = Vagtopgaver.OrderByDescending(o => !o.ErAfsluttet && !o.ErFuldtBemandet()).ThenBy(o => o.Starttid).ToList(); // Kommende vagter der mangler folk først
            } // Slut på else if
            else // Standard: kommende vagter øverst
            { // Start på else
                Vagtopgaver = Vagtopgaver.OrderBy(o => o.ErAfsluttet).ThenBy(o => o.Starttid).ToList(); // Kommende først (tidligste øverst), afsluttede til sidst
            } // Slut på else

            return Page(); // Viser siden
        } // Slut på metoden

        // US19: arkiverer en vagtopgave (den slettes ikke, så rapporter og historik bevares)
        public IActionResult OnPostArkiver(int id) // Kører når administratoren trykker på Arkiver
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke administrator

            Vagtopgave? opgave = _opgaveRepo.HentMedId(id); // Find vagten
            if (opgave == null) // Hvis vagten ikke findes
            { // Start på if
                TempData["SletFejl"] = "Vagten findes ikke."; // Rød besked
                return RedirectToPage(); // Tilbage til listen
            } // Slut på if

            if (opgave.ErAfsluttet == false && opgave.AktiveTildelinger.Count > 0) // En kommende vagt med medarbejdere
            { // Start på if
                TempData["SletFejl"] = "Vagten for " + opgave.Virksomhed + " kan ikke arkiveres, fordi der er medarbejdere på den. Fjern dem først under Administrer."; // Rød besked
                return RedirectToPage(); // Tilbage til listen
            } // Slut på if

            _opgaveRepo.SaetArkiveret(id, true); // Arkiverer vagten
            TempData["SletBesked"] = "Vagten for " + opgave.Virksomhed + " er arkiveret. Du kan finde den under Arkiv."; // Grøn besked
            return RedirectToPage(); // Tilbage til listen
        } // Slut på metoden

        // US19: gør en arkiveret vagtopgave aktiv igen
        public IActionResult OnPostGendan(int id) // Kører når administratoren trykker på Gendan
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) return RedirectToPage("/Login"); // Ikke logget ind
            if (HttpContext.Session.ErAdministrator() == false) return RedirectToPage("/IngenAdgang"); // Ikke administrator

            _opgaveRepo.SaetArkiveret(id, false); // Aktiv igen
            TempData["SletBesked"] = "Vagten er gendannet og står igen i listen."; // Grøn besked
            return RedirectToPage(new { visning = "arkiv" }); // Bliver i arkivet
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
