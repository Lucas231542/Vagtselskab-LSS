// Udviklet af Ahmad Jakob Meshal (US1, US2, US3 og US8)
namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Kontrakt for at hente vagtopgaver med bestilling, tildelinger og rapporter.
    public interface IVagtopgaveRepo // Interfacet som VagtopgaveRepo følger
    { // Start på interfacet
        List<Vagtopgave> HentAlle(); // US1: alle vagtopgaver, der ikke er arkiveret
        List<Vagtopgave> HentArkiverede(); // US19: de arkiverede vagtopgaver
        List<Vagtopgave> HentForKunde(int kundeId); // US8: kun én kundes vagtopgaver
        Vagtopgave? HentMedId(int vagtId); // US2 og US3: én vagtopgave (null hvis den ikke findes)
        void SaetArkiveret(int vagtId, bool arkiveret); // US19: arkiver (true) eller gendan (false) en vagtopgave
    } // Slut på interfacet
} // Slut på navnerummet
