// Udviklet af Ahmad Jakob Meshal (US2 og US3)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Vagttildeling fra klassediagrammet: kobler én medarbejder til én vagtopgave.
    // I databasen er det en række i holdets tabel Tilmelding.
    public class Vagttildeling // Klassen der beskriver én tildeling
    { // Start på klassen
        public const string StatusAktiv = "Aktiv"; // Status når medarbejderen står på opgaven

        public int Id { get; set; } // Tildelingens nummer
        public DateTime Tildelingsdato { get; set; } // Hvornår administratoren lavede tildelingen
        public string Status { get; set; } = StatusAktiv; // Tildelingens status (tekst, som i klassediagrammet)

        public int VagtopgaveId { get; set; } // Hvilken opgave (VagtId i databasen)
        public Vagtopgave? Vagtopgave { get; set; } // Selve opgaven, hvis den er hentet
        public int MedarbejderId { get; set; } // Hvilken medarbejder (BrugerId i databasen)
        public Medarbejder? Medarbejder { get; set; } // Selve medarbejderen, hvis den er hentet
        public int? AdministratorId { get; set; } // Hvilken administrator der lavede tildelingen (kan mangle i gamle rækker)

        public bool ErAktiv => Status == StatusAktiv; // Sand hvis tildelingen tæller med i bemandingen
    } // Slut på klassen
} // Slut på navnerummet
