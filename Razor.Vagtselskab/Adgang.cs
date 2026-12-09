// Udviklet af Ahmad Jakob Meshal (US1, US2, US3 og US8)
using VagtLib; // Holdets klasser (Bruger og IBrugerRepo)

namespace Razor.Vagtselskab // Samme navnerum som holdets login-side
{ // Start på navnerummet
    // Adgang læser de oplysninger, som holdets login-side gemmer i sessionen,
    // så de nye sider kan tjekke "Givet at administratoren/kunden er logget ind".
    public static class Adgang // Statisk klasse med hjælpemetoder
    { // Start på klassen
        public static bool ErLoggetInd(this ISession session) // Er nogen logget ind?
        { // Start på metoden
            return session.GetString("ErLoggetInd") == "true"; // Holdets login gemmer "true"
        } // Slut på metoden

        public static bool ErAdministrator(this ISession session) // Er det en administrator?
        { // Start på metoden
            return session.ErLoggetInd() && session.GetString("ErLeder") == "True"; // Holdets login gemmer ErLeder som "True"/"False"
        } // Slut på metoden

        public static int? BrugerId(this ISession session) // Id på den der er logget ind
        { // Start på metoden
            return session.ErLoggetInd() ? session.GetInt32("BrugerId") : null; // Null hvis ingen er logget ind
        } // Slut på metoden

        public static bool ErKunde(this ISession session, IBrugerRepo brugerRepo) // Er det en kunde?
        { // Start på metoden
            int? id = session.BrugerId(); // Finder id'et
            if (id == null) return false; // Ingen er logget ind
            Bruger? bruger = brugerRepo.GetById(id.Value); // Holdets login gemmer ikke ErKunde, så vi slår brugeren op
            return bruger != null && bruger.ErKunde; // Sand hvis brugeren er kunde
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
