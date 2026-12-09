// Udviklet af Ahmad Jakob Meshal (US2)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Fravær fra klassediagrammet: en fridag eller godkendt ferie.
    // Reglen fra diagrammet: ingen tildeling ved registreret fri eller godkendt ferie.
    public class Fravær // Klassen der beskriver ét fravær
    { // Start på klassen
        public const string StatusAnnulleret = "Annulleret"; // Et annulleret fravær tæller ikke

        public int Id { get; set; } // Fraværets nummer
        public string Type { get; set; } = "Fridag"; // "Fridag" eller "Ferie"
        public DateOnly Startdato { get; set; } // Første fridag
        public DateOnly Slutdato { get; set; } // Sidste fridag
        public string Status { get; set; } = "Registreret"; // Fraværets status
        public int MedarbejderId { get; set; } // Hvilken medarbejder der har fri

        public bool ErGældende => Status != StatusAnnulleret; // Sand hvis fraværet stadig gælder

        public bool Overlapper(DateTime start, DateTime slut) // Metode fra klassediagrammet
        { // Start på metoden
            DateTime friStart = Startdato.ToDateTime(TimeOnly.MinValue); // Fri fra kl. 00:00 på første dag
            DateTime friSlut = Slutdato.AddDays(1).ToDateTime(TimeOnly.MinValue); // Fri til kl. 00:00 dagen efter sidste dag
            return friStart < slut && friSlut > start; // Sand hvis tidsrummene rører hinanden
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
