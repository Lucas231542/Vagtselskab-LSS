// Udviklet af Ahmad Jakob Meshal
// US21 (Admin skal bekræfte bestilling): Som administrator vil jeg kunne se og bekræfte nye bestillinger fra kunder,
// så det kun er godkendte bestillinger, der bliver til vagtopgaver.
using Microsoft.AspNetCore.Mvc; // Bruges til IActionResult
using Microsoft.AspNetCore.Mvc.RazorPages; // Bruges til PageModel
using VagtLib; // Her ligger Vagtbestilling og IVagtbestillingRepo

namespace Razor.Vagtselskab.Pages.Admin // Navnerum for administratorens sider
{ // Start på navnerummet
    public class BestillingerModel : PageModel // Modellen til siden Bestillinger
    { // Start på klassen
        private IVagtbestillingRepo _bestillingRepo; // Repo der henter og ændrer bestillinger

        public BestillingerModel(IVagtbestillingRepo bestillingRepo) // Konstruktør, repo'et kommer fra Program.cs
        { // Start på konstruktøren
            _bestillingRepo = bestillingRepo; // Gemmer repo'et i en variabel
        } // Slut på konstruktøren

        public List<Vagtbestilling> Afventende { get; set; } = new List<Vagtbestilling>(); // Bestillingerne der vises på siden

        public IActionResult OnGet() // Kører når siden bliver åbnet
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            Afventende = _bestillingRepo.HentAfventende(); // Hent alle bestillinger der afventer
            return Page(); // Vis siden
        } // Slut på metoden

        public IActionResult OnPostBekraeft(int id) // Kører når administratoren trykker på Bekræft
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            int? adminId = HttpContext.Session.BrugerId(); // Nummeret på administratoren der er logget ind
            if (adminId == null) // Hvis nummeret mangler i sessionen
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            bool ok = _bestillingRepo.Bekraeft(id, adminId.Value); // Bekræft bestillingen i databasen

            if (ok == true) // Hvis det lykkedes
            { // Start på if
                TempData["BestillingBesked"] = "Bestilling nr. " + id + " er bekræftet."; // Grøn besked
            } // Slut på if
            else // Hvis det ikke lykkedes
            { // Start på else
                TempData["BestillingFejl"] = "Bestilling nr. " + id + " kunne ikke bekræftes. Den afventer måske ikke længere."; // Rød besked
            } // Slut på else

            return RedirectToPage(); // Vis listen igen
        } // Slut på metoden

        public IActionResult OnPostAfvis(int id) // Kører når administratoren trykker på Afvis
        { // Start på metoden
            if (HttpContext.Session.ErLoggetInd() == false) // Hvis brugeren ikke er logget ind
            { // Start på if
                return RedirectToPage("/Login"); // Send brugeren til login
            } // Slut på if
            if (HttpContext.Session.ErAdministrator() == false) // Hvis brugeren ikke er administrator
            { // Start på if
                return RedirectToPage("/IngenAdgang"); // Send brugeren til ingen adgang
            } // Slut på if

            bool ok = _bestillingRepo.Afvis(id); // Afvis bestillingen i databasen

            if (ok == true) // Hvis det lykkedes
            { // Start på if
                TempData["BestillingBesked"] = "Bestilling nr. " + id + " er afvist."; // Grøn besked
            } // Slut på if
            else // Hvis det ikke lykkedes
            { // Start på else
                TempData["BestillingFejl"] = "Bestilling nr. " + id + " kunne ikke afvises. Den afventer måske ikke længere."; // Rød besked
            } // Slut på else

            return RedirectToPage(); // Vis listen igen
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
