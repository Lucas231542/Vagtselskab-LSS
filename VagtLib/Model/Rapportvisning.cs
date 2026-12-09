// Udviklet af Ahmad Jakob Meshal (US8)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Rapportvisning samler det kunden skal se om en vagtrapport (US8).
    // Selve rapporten er holdets VagtRapport. Her lægges tidspunkt, forfatter og opgave til.
    public class Rapportvisning // Klassen der viser én rapport
    { // Start på klassen
        public VagtRapport VagtRapport { get; set; } = new VagtRapport(); // Holdets rapport-objekt

        public int Id => VagtRapport.VagtRapportId; // Rapportens nummer
        public string Indhold => VagtRapport.Rapport; // Rapportens tekst
        public DateTime OprettetTidspunkt { get; set; } // Hvornår rapporten blev skrevet
        public string SkrevetAf { get; set; } = ""; // Navnet på medarbejderen der skrev den
        public Vagtopgave? Vagtopgave { get; set; } // Opgaven rapporten handler om
    } // Slut på klassen
} // Slut på navnerummet
