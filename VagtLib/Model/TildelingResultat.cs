// Udviklet af Ahmad Jakob Meshal (US2 og US3)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Svaret når administratoren tildeler eller fjerner en medarbejder.
    public class TildelingResultat // Klassen der beskriver svaret
    { // Start på klassen
        public bool Ok { get; } // Sand hvis det lykkedes
        public string Besked { get; } // Beskeden der vises til administratoren

        private TildelingResultat(bool ok, string besked) // Konstruktøren er privat, så man bruger metoderne nedenfor
        { // Start på konstruktøren
            Ok = ok; // Gemmer om det lykkedes
            Besked = besked; // Gemmer beskeden
        } // Slut på konstruktøren

        public static TildelingResultat Lykkedes(string besked) => new TildelingResultat(true, besked); // Laver et "det lykkedes"-svar
        public static TildelingResultat Fejl(string besked) => new TildelingResultat(false, besked); // Laver et "det gik galt"-svar
    } // Slut på klassen
} // Slut på navnerummet
