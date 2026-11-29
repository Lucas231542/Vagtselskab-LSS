// Udviklet af Ahmad Jakob Meshal (US8)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Vagtbestilling fra klassediagrammet: kundens bestilling, som kan indeholde flere vagtopgaver.
    public class Vagtbestilling // Klassen der beskriver én bestilling
    { // Start på klassen
        public const string StatusAfventer = "Afventer"; // Bestillingen venter på LSS
        public const string StatusBekræftet = "Bekræftet"; // LSS har bekræftet bestillingen
        public const string StatusAnnulleret = "Annulleret"; // Kunden har aflyst

        public int Id { get; set; } // Bestillingens nummer
        public DateTime Bestillingsdato { get; set; } // Hvornår kunden bestilte
        public string Status { get; set; } = StatusAfventer; // Bestillingens status

        public int KundeId { get; set; } // Hvilken kunde der har bestilt
        public Kunde? Kunde { get; set; } // Selve kunden, hvis den er hentet
        public Bekræftelse? Bekræftelse { get; set; } // LSS' bekræftelse (kan mangle)
        public List<Vagtopgave> Opgaver { get; set; } = new(); // Opgaverne i bestillingen

        public bool ErBekræftet => Bekræftelse != null && Bekræftelse.ErSendt; // Sand når bekræftelsen er sendt til kunden

        public void TilføjOpgave(Vagtopgave opgave) // Metode fra klassediagrammet
        { // Start på metoden
            opgave.Vagtbestilling = this; // Opgaven får at vide hvilken bestilling den hører til
            Opgaver.Add(opgave); // Opgaven lægges i bestillingens liste
        } // Slut på metoden

        public void Annuller() // Metode fra klassediagrammet
        { // Start på metoden
            Status = StatusAnnulleret; // Bestillingen markeres som aflyst
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
