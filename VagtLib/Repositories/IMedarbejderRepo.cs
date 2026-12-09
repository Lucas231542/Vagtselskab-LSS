// Udviklet af Ahmad Jakob Meshal (US2 og US3)
namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Kontrakt for at hente medarbejdere med deres aktive tildelinger og fravær.
    public interface IMedarbejderRepo // Interfacet som MedarbejderRepo følger
    { // Start på interfacet
        List<Medarbejder> HentAlle(); // Alle medarbejdere (til listen i US2)
        Medarbejder? HentMedId(int medarbejderId); // Én medarbejder (null hvis den ikke findes)
    } // Slut på interfacet
} // Slut på navnerummet
