// Udviklet af Ahmad Jakob Meshal
using Microsoft.AspNetCore.Mvc.RazorPages; // Razor Pages

namespace Razor.Vagtselskab.Pages // Samme navnerum som holdets sider
{ // Start på navnerummet
    // Vises når en bruger er logget ind, men prøver at åbne en side for en anden rolle.
    public class IngenAdgangModel : PageModel // Sidens model
    { // Start på klassen
        public void OnGet() // Kører når siden åbnes
        { // Start på metoden
            Response.StatusCode = 403; // 403 betyder "adgang nægtet"
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
