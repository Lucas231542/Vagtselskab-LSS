// Udviklet af Ahmad Jakob Meshal (US2 og US3)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Medarbejder fra klassediagrammet. Den bygger oven på holdets Bruger (hvor ErMedarbejder = 1).
    public class Medarbejder // Klassen der beskriver én medarbejder
    { // Start på klassen
        public Bruger Bruger { get; set; } = new Bruger(); // Holdets bruger-objekt med navn, email osv.

        public int Id => Bruger.BrugerId; // Medarbejderens nummer
        public string Navn => Bruger.Navn; // Medarbejderens navn
        public string Email => Bruger.Email; // Medarbejderens email
        public string Telefon => Bruger.Telefonnummer; // Medarbejderens telefonnummer

        public List<Vagttildeling> Tildelinger { get; set; } = new(); // De opgaver medarbejderen står på
        public List<Fravær> Fravær { get; set; } = new(); // Fridage og ferie

        public bool ErLedig(DateTime start, DateTime slut) // Metode fra klassediagrammet
        { // Start på metoden
            bool harAndenVagt = Tildelinger.Any(t => t.ErAktiv && t.Vagtopgave != null && t.Vagtopgave.Starttid < slut && t.Vagtopgave.Sluttid > start); // Står medarbejderen på en anden opgave i samme tidsrum?
            bool harFri = Fravær.Any(f => f.ErGældende && f.Overlapper(start, slut)); // Har medarbejderen fri eller ferie i tidsrummet?
            return !harAndenVagt && !harFri; // Ledig kun hvis ingen af delene passer
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
