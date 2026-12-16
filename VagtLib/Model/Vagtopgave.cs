// Udviklet af Ahmad Jakob Meshal (US1, US2, US3 og US8)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Vagtopgave fra klassediagrammet. Den bygger oven på holdets Vagt-klasse, så holdets kode ikke ændres.
    public class Vagtopgave // Klassen der beskriver én vagtopgave
    { // Start på klassen
        public Vagt Vagt { get; set; } = new Vagt(); // Holdets vagt-objekt med alle oplysninger fra tabellen vagter

        public int Id => Vagt.VagtId; // Opgavens nummer (hentes fra holdets VagtId)
        public DateTime Starttid => Vagt.StartTid; // Hvornår opgaven starter
        public DateTime Sluttid => Vagt.SlutTid; // Hvornår opgaven slutter (kan være dagen efter)
        public string Adresse => Vagt.Adresse; // Hvor opgaven foregår
        public string KundensOpgavebeskrivelse => Vagt.KundensOpgaveBeskrivelse; // Hvad kunden har skrevet
        public string LSSBeskrivelse => Vagt.LSSBeskrivelse; // Hvad LSS har skrevet
        public string Krav => Vagt.Krav; // Krav til medarbejderne
        public int AntalMedarbejdere => Vagt.AntalMedarbejder; // Hvor mange medarbejdere opgaven skal have

        public Vagtbestilling? Vagtbestilling { get; set; } // Bestillingen opgaven hører til (kan mangle)
        public List<Vagttildeling> Tildelinger { get; set; } = new(); // Medarbejderne der er tildelt opgaven
        public List<Rapportvisning> Rapporter { get; set; } = new(); // Rapporterne der er skrevet om opgaven

        public DateTime Dato => Starttid.Date; // Dagen findes ud fra Starttid (står i klassediagrammet)
        public string Virksomhed => Vagtbestilling?.Kunde?.Virksomhedsnavn ?? Vagt.Virksomhed; // Kundens navn via bestillingen, ellers holdets felt
        public List<Vagttildeling> AktiveTildelinger => Tildelinger.Where(t => t.ErAktiv).ToList(); // Kun de tildelinger der tæller med
        public int Mangler => Math.Max(0, AntalMedarbejdere - AktiveTildelinger.Count); // Hvor mange der mangler (aldrig under 0)
        public bool ErAfsluttet => Sluttid < DateTime.Now; // Sand hvis opgaven allerede er slut
        public bool ErArkiveret => Vagt.Arkiveret; // US5/US19: sand hvis vagten er arkiveret
        public bool KanRettesAfKunde => Vagtbestilling != null && Vagtbestilling.Status == Vagtbestilling.StatusAfventer && !ErAfsluttet && !ErArkiveret; // US5/US6: kunden må kun rette eller annullere, før LSS har bekræftet

        public bool ErFuldtBemandet() // Metode fra klassediagrammet
        { // Start på metoden
            return AktiveTildelinger.Count >= AntalMedarbejdere; // Fuldt bemandet når aktive tildelinger = AntalMedarbejdere
        } // Slut på metoden

        public bool HarMedarbejder(int medarbejderId) // Tjekker om en bestemt medarbejder allerede står på opgaven
        { // Start på metoden
            return AktiveTildelinger.Any(t => t.MedarbejderId == medarbejderId); // Sand hvis medarbejderen findes blandt de aktive
        } // Slut på metoden

        public void OpdaterLSSBeskrivelse(string tekst) // Metode fra klassediagrammet
        { // Start på metoden
            Vagt.LSSBeskrivelse = tekst; // Gemmer LSS' nye beskrivelse i holdets vagt-objekt
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
