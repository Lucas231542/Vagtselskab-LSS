// Udviklet af Ahmad Jakob Meshal (US2 og US3)
namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // TildelingService henter objekterne, lader klasserne fra klassediagrammet afgøre reglerne
    // (Administrator.TildelVagt, Vagtopgave.ErFuldtBemandet, Medarbejder.ErLedig) og gemmer resultatet.
    public class TildelingService // Klassen med logikken for US2 og US3
    { // Start på klassen
        private readonly IVagtopgaveRepo _opgaveRepo; // Henter vagtopgaver
        private readonly IMedarbejderRepo _medarbejderRepo; // Henter medarbejdere
        private readonly IBrugerRepo _brugerRepo; // Holdets bruger-repo (bruges til at finde administratoren)
        private readonly IVagttildelingRepo _tildelingRepo; // Gemmer og fjerner tildelinger

        public TildelingService(IVagtopgaveRepo opgaveRepo, IMedarbejderRepo medarbejderRepo, IBrugerRepo brugerRepo, IVagttildelingRepo tildelingRepo) // Konstruktør
        { // Start på konstruktøren
            _opgaveRepo = opgaveRepo; // Gemmer opgave-repo
            _medarbejderRepo = medarbejderRepo; // Gemmer medarbejder-repo
            _brugerRepo = brugerRepo; // Gemmer holdets bruger-repo
            _tildelingRepo = tildelingRepo; // Gemmer tildelings-repo
        } // Slut på konstruktøren

        public TildelingResultat TildelMedarbejder(int vagtId, int medarbejderId, int administratorId) // US2
        { // Start på metoden
            Vagtopgave? opgave = _opgaveRepo.HentMedId(vagtId); // Finder vagten
            if (opgave == null) // Findes vagten ikke?
            { // Start på if
                return TildelingResultat.Fejl("Vagten findes ikke."); // Fejlbesked
            } // Slut på if

            Medarbejder? medarbejder = _medarbejderRepo.HentMedId(medarbejderId); // Finder medarbejderen
            if (medarbejder == null) // Findes medarbejderen ikke (eller er det ikke en medarbejder)?
            { // Start på if
                return TildelingResultat.Fejl("Vælg en gyldig medarbejder."); // Fejlbesked
            } // Slut på if

            Bruger? bruger = _brugerRepo.GetById(administratorId); // Finder den der er logget ind (holdets repo)
            if (bruger == null || !bruger.ErLeder) // Er det ikke en administrator?
            { // Start på if
                return TildelingResultat.Fejl("Kun en administrator kan tildele vagter."); // Fejlbesked
            } // Slut på if
            Administrator administrator = new Administrator { Bruger = bruger }; // Laver administrator-objektet

            try // Prøver at tildele
            { // Start på try
                Vagttildeling tildeling = administrator.TildelVagt(opgave, medarbejder); // Reglerne tjekkes i Administrator-klassen
                _tildelingRepo.Opret(tildeling); // Gemmer tildelingen i databasen
                return TildelingResultat.Lykkedes($"{medarbejder.Navn} er nu sat på vagten."); // Succes-besked
            } // Slut på try
            catch (InvalidOperationException fejl) // En regel blev brudt
            { // Start på catch
                return TildelingResultat.Fejl(fejl.Message); // Forklaringen vises til administratoren
            } // Slut på catch
        } // Slut på metoden

        public TildelingResultat FjernMedarbejder(int vagtId, int medarbejderId) // US3
        { // Start på metoden
            Vagtopgave? opgave = _opgaveRepo.HentMedId(vagtId); // Finder vagten
            if (opgave == null) // Findes vagten ikke?
            { // Start på if
                return TildelingResultat.Fejl("Vagten findes ikke."); // Fejlbesked
            } // Slut på if

            Vagttildeling? tildeling = opgave.AktiveTildelinger.FirstOrDefault(t => t.MedarbejderId == medarbejderId); // Finder medarbejderens tildeling på vagten
            if (tildeling == null) // Står medarbejderen ikke på vagten?
            { // Start på if
                return TildelingResultat.Fejl("Medarbejderen står ikke på denne vagt."); // Fejlbesked
            } // Slut på if

            _tildelingRepo.Fjern(tildeling.Id); // Sletter tildelingen i databasen
            return TildelingResultat.Lykkedes($"{tildeling.Medarbejder?.Navn} er fjernet fra vagten."); // Succes-besked
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
