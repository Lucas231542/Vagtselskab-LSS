// Udviklet af Ahmad Jakob Meshal (US8)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Kunde fra klassediagrammet. Den bygger oven på holdets Bruger (hvor ErKunde = 1).
    public class Kunde // Klassen der beskriver en kunde (virksomhed)
    { // Start på klassen
        public Bruger Bruger { get; set; } = new Bruger(); // Holdets bruger-objekt

        public int Id => Bruger.BrugerId; // Kundens nummer
        public string Virksomhedsnavn => Bruger.Navn; // Virksomhedens navn (står i Navn hos holdet)
        public string Email => Bruger.Email; // Kundens email
        public string Telefon => Bruger.Telefonnummer; // Kundens telefonnummer

        public List<Vagtbestilling> Bestillinger { get; set; } = new(); // Kundens vagtbestillinger
    } // Slut på klassen
} // Slut på navnerummet
