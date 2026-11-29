// Udviklet af Ahmad Jakob Meshal
// Tests af metoderne fra klassediagrammet, som US1, US2, US3 og US8 bygger på.
using VagtLib; // Klasserne der testes

namespace VagtLib.Tests // Navnerum for testene
{ // Start på navnerummet
    public class DomaeneTests // Testklassen
    { // Start på klassen
        private static Vagtopgave LavOpgave(DateTime start, DateTime slut, int antal) => new Vagtopgave { Vagt = new Vagt { VagtId = 1, StartTid = start, SlutTid = slut, Dato = start.Date, AntalMedarbejder = antal } }; // Hjælper der laver en opgave

        [Fact] // US1: fuldt bemandet
        public void ErFuldtBemandet_taeller_kun_aktive_tildelinger() // Testens navn
        { // Start på testen
            Vagtopgave o = LavOpgave(new DateTime(2026, 12, 10, 18, 0, 0), new DateTime(2026, 12, 11, 2, 0, 0), 2); // Vagt der skal have 2
            o.Tildelinger.Add(new Vagttildeling { MedarbejderId = 1, Status = "Aktiv" }); // Én aktiv
            o.Tildelinger.Add(new Vagttildeling { MedarbejderId = 2, Status = "Afsluttet" }); // Én der ikke tæller
            Assert.False(o.ErFuldtBemandet()); // Ikke fuld endnu
            Assert.Equal(1, o.Mangler); // Der mangler én
            o.Tildelinger.Add(new Vagttildeling { MedarbejderId = 3, Status = "Aktiv" }); // En aktiv mere
            Assert.True(o.ErFuldtBemandet()); // Nu er den fuld
        } // Slut på testen

        [Fact] // US1: dag og virksomhed i vagtplanen
        public void Dag_kommer_fra_Starttid_og_virksomhed_fra_bestillingens_kunde() // Testens navn
        { // Start på testen
            Vagtopgave o = LavOpgave(new DateTime(2026, 12, 12, 15, 0, 0), new DateTime(2026, 12, 12, 23, 30, 0), 3); // Julekoncerten
            Vagtbestilling b = new Vagtbestilling { Kunde = new Kunde { Bruger = new Bruger { Navn = "Arena Næstved" } } }; // Bestilling fra Arena
            b.TilføjOpgave(o); // Metoden fra diagrammet kobler dem
            Assert.Equal(new DateTime(2026, 12, 12), o.Dato); // Dagen er fra Starttid
            Assert.Equal("Arena Næstved", o.Virksomhed); // Virksomheden er fra kunden
        } // Slut på testen

        [Fact] // US2: fravær over midnat
        public void Fravaer_rammer_en_vagt_der_gaar_over_midnat() // Testens navn
        { // Start på testen
            Fravær fri = new Fravær { Startdato = new DateOnly(2026, 12, 11), Slutdato = new DateOnly(2026, 12, 11) }; // Fri 11. december
            Assert.True(fri.Overlapper(new DateTime(2026, 12, 10, 18, 0, 0), new DateTime(2026, 12, 11, 2, 0, 0))); // Vagten slutter kl. 2 den 11.
            Assert.False(fri.Overlapper(new DateTime(2026, 12, 12, 8, 0, 0), new DateTime(2026, 12, 12, 16, 0, 0))); // Dagen efter er fin
        } // Slut på testen

        [Fact] // US2: ErLedig
        public void ErLedig_er_falsk_ved_anden_vagt_og_ved_ferie() // Testens navn
        { // Start på testen
            Medarbejder m = new Medarbejder { Bruger = new Bruger { BrugerId = 1, Navn = "Mikkel Hansen" } }; // En medarbejder
            DateTime start = new DateTime(2026, 12, 10, 20, 0, 0); // Ny vagt starter
            DateTime slut = new DateTime(2026, 12, 11, 4, 0, 0); // og slutter
            Assert.True(m.ErLedig(start, slut)); // Ledig fra start
            m.Tildelinger.Add(new Vagttildeling { Status = "Aktiv", Vagtopgave = LavOpgave(new DateTime(2026, 12, 10, 18, 0, 0), new DateTime(2026, 12, 11, 2, 0, 0), 1) }); // Står på en vagt samme aften
            Assert.False(m.ErLedig(start, slut)); // Nu er han ikke ledig
            Medarbejder jonas = new Medarbejder(); // En anden medarbejder
            jonas.Fravær.Add(new Fravær { Type = "Ferie", Startdato = new DateOnly(2026, 12, 9), Slutdato = new DateOnly(2026, 12, 11), Status = "Godkendt" }); // Ferie
            Assert.False(jonas.ErLedig(start, slut)); // Ikke ledig på ferie
            jonas.Fravær[0].Status = Fravær.StatusAnnulleret; // Ferien aflyses
            Assert.True(jonas.ErLedig(start, slut)); // Så er han ledig igen
        } // Slut på testen

        [Fact] // US8: bekræftelse
        public void Bestilling_er_bekraeftet_foerst_naar_bekraeftelsen_er_sendt() // Testens navn
        { // Start på testen
            Vagtbestilling b = new Vagtbestilling(); // Ny bestilling
            Assert.False(b.ErBekræftet); // Ingen bekræftelse
            b.Bekræftelse = new Bekræftelse(); // Bekræftelse oprettet
            Assert.False(b.ErBekræftet); // Men ikke sendt
            b.Bekræftelse.Send(); // Metoden fra diagrammet
            Assert.True(b.ErBekræftet); // Nu er den bekræftet
        } // Slut på testen
    } // Slut på klassen
} // Slut på navnerummet
