// Udviklet af Ahmad Jakob Meshal (US8)
namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Kontrakt for at hente en vagtrapport til en kunde.
    public interface IRapportvisningRepo // Interfacet som RapportvisningRepo følger
    { // Start på interfacet
        Rapportvisning? HentForKunde(int rapportId, int kundeId); // Null hvis rapporten ikke findes eller tilhører en anden kunde
    } // Slut på interfacet
} // Slut på navnerummet
