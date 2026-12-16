using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VagtLib;

namespace Razor.Vagtselskab
{
    public class LoginModel : PageModel
    {

        private readonly IBrugerRepo _brugerRepo;

        // Dependency injection: repo'et gives til siden via konstruktøren (kap 10)
        public LoginModel(IBrugerRepo brugerRepo)
        {
            _brugerRepo = brugerRepo;
        }

        [BindProperty] public string Brugernavn { get; set; } = "";

        [BindProperty] public string Adgangskode { get; set; } = "";

        [BindProperty] public bool HuskMig { get; set; } = false;
        public string Fejl { get; set; } = "";

        public void OnGet()
        {
            var gemtBrugernavn = Request.Cookies["BrugerNavn"];
            if (!string.IsNullOrEmpty(gemtBrugernavn))
            {
                Brugernavn = gemtBrugernavn;
            }
        }

        public IActionResult OnPost()
        {
            // Rettet af Ahmad Jakob Meshal (US13): tomme felter gav en fejlside
            if (string.IsNullOrWhiteSpace(Brugernavn) || string.IsNullOrWhiteSpace(Adgangskode)) // Mangler der noget?
            {
                Fejl = "Skriv både brugernavn og adgangskode."; // Fejlbesked
                return Page(); // Viser siden igen
            }

            // Spørger databasen om brugernavn og adgangskode passer 

            Bruger? bruger = _brugerRepo.Login(Brugernavn, Adgangskode);

            if (bruger == null)
            {
                Fejl = "Forkert brugernavn eller adgangskode.";
                return Page();
            }

            HttpContext.Session.SetString("ErLoggetInd", "true");

            HttpContext.Session.SetInt32("BrugerId", bruger.BrugerId); // Systemet husker brugeren igennem brugerIdet. Dette gør at programmet loader hurtigere, så den ikke skal ind og læse databasen igennem

            HttpContext.Session.SetString("Brugernavn", bruger.Brugernavn);

            HttpContext.Session.SetString("ErLeder", bruger.ErLeder.ToString()); // Opretetlse af ny variabel i session som gemmer nuværende brugerens rolle 

            HttpContext.Session.SetString("ErMedarbejder", bruger.ErMedarbejder.ToString()); // Opretetlse af ny variabel i session som gemmer nuværende brugerens rolle

            HttpContext.Session.SetString("ErKunde", bruger.ErKunde.ToString()); // Opretetlse af ny variabel i session som gemmer nuværende brugerens rolle

            if (HuskMig)
            {
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true // Sikre at cookies ikke kan stjæles.
                };
                Response.Cookies.Append("BrugerNavn", Brugernavn, cookieOptions);
            }
            else
            {
                Response.Cookies.Delete("BrugerNavn");
            }

            return RedirectToPage("/Dashboard"); // Sender videre til dashboardet, der passer til rollen
        }
    }
}
