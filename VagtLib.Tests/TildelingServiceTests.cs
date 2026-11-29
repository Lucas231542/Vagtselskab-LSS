// Udviklet af Ahmad Jakob Meshal
// Tests af US2 (tildele vagt) og US3 (fjern fra vagtopgave) efter acceptkriterierne: Givet / Når / Så.
using VagtLib; // Klasserne der testes

namespace VagtLib.Tests // Navnerum for testene
{ // Start på navnerummet
    public class TildelingServiceTests // Testklassen
    { // Start på klassen
        private readonly FalskDatabase _db = new(); // Ny falsk database til hver test
        private readonly TildelingService _service; // Servicen der testes

        public TildelingServiceTests() // Kører før hver test
        { // Start på konstruktøren
            _service = new TildelingService(new FalskVagtopgaveRepo(_db), new FalskMedarbejderRepo(_db), new FalskBrugerRepo(_db), new FalskVagttildelingRepo(_db)); // Servicen med falske repos
            _db.Brugere[0] = new Bruger { BrugerId = 0, Navn = "Lars Jensen", ErLeder = true }; // Administrator (id 0 som i holdets data)
            _db.Brugere[1] = new Bruger { BrugerId = 1, Navn = "Mikkel Hansen", ErMedarbejder = true }; // Medarbejder
            _db.Brugere[2] = new Bruger { BrugerId = 2, Navn = "Emma Nielsen", ErMedarbejder = true }; // Medarbejder
            _db.Brugere[3] = new Bruger { BrugerId = 3, Navn = "Jonas Petersen", ErMedarbejder = true }; // Medarbejder på ferie
            _db.Brugere[4] = new Bruger { BrugerId = 4, Navn = "Dansk Industri", ErKunde = true }; // Kunde
            _db.Fravær.Add(new Fravær { MedarbejderId = 3, Type = "Ferie", Startdato = new DateOnly(2026, 12, 9), Slutdato = new DateOnly(2026, 12, 11), Status = "Godkendt" }); // Jonas' ferie
            _db.Vagter[10] = new Vagt { VagtId = 10, StartTid = new DateTime(2026, 12, 10, 18, 0, 0), SlutTid = new DateTime(2026, 12, 11, 2, 0, 0), AntalMedarbejder = 1 }; // Firmafest, 1 plads
            _db.Vagter[11] = new Vagt { VagtId = 11, StartTid = new DateTime(2026, 12, 10, 20, 0, 0), SlutTid = new DateTime(2026, 12, 11, 4, 0, 0), AntalMedarbejder = 2 }; // Nattevagt samme aften
            _db.Vagter[12] = new Vagt { VagtId = 12, StartTid = new DateTime(2026, 12, 12, 15, 0, 0), SlutTid = new DateTime(2026, 12, 12, 23, 30, 0), AntalMedarbejder = 3 }; // Julekoncert
        } // Slut på konstruktøren

        private bool StaarPaa(int vagtId, int medarbejderId) => _db.Tildelinger.Any(t => t.VagtopgaveId == vagtId && t.MedarbejderId == medarbejderId); // Hjælper: står medarbejderen på vagten?

        [Fact] // US2: hovedscenariet
        public void US2_Naar_admin_angiver_en_medarbejder_saa_kobles_medarbejderen_til_vagten() // Testens navn
        { // Start på testen
            TildelingResultat r = _service.TildelMedarbejder(12, 1, administratorId: 0); // Når administratoren angiver Mikkel
            Assert.True(r.Ok); // Det lykkedes
            Assert.True(StaarPaa(12, 1)); // Så er Mikkel koblet til vagten
            Assert.Equal(0, _db.Tildelinger.Single().AdministratorId); // Administratoren er gemt på tildelingen
        } // Slut på testen

        [Fact] // US2: samme medarbejder to gange
        public void US2_Samme_medarbejder_kan_ikke_tildeles_to_gange() // Testens navn
        { // Start på testen
            _service.TildelMedarbejder(12, 1, 0); // Første gang
            Assert.False(_service.TildelMedarbejder(12, 1, 0).Ok); // Anden gang afvises
            Assert.Single(_db.Tildelinger); // Stadig kun én række
        } // Slut på testen

        [Fact] // US2: fuldt bemandet
        public void US2_Fuldt_bemandet_vagt_afviser_flere() // Testens navn
        { // Start på testen
            _service.TildelMedarbejder(10, 1, 0); // Firmafesten har nu sin ene plads besat
            TildelingResultat r = _service.TildelMedarbejder(10, 2, 0); // Emma prøves også
            Assert.False(r.Ok); // Afvist
            Assert.Contains("fuldt bemandet", r.Besked); // Med den rigtige forklaring
        } // Slut på testen

        [Fact] // US2: overlappende vagter
        public void US2_Medarbejder_kan_ikke_staa_paa_to_vagter_samtidig() // Testens navn
        { // Start på testen
            _service.TildelMedarbejder(10, 2, 0); // Emma på firmafesten kl. 18-02
            Assert.False(_service.TildelMedarbejder(11, 2, 0).Ok); // Nattevagten kl. 20-04 afvises
            Assert.False(StaarPaa(11, 2)); // Hun står ikke på nattevagten
        } // Slut på testen

        [Fact] // US2: ferie
        public void US2_Medarbejder_paa_ferie_kan_ikke_tildeles() // Testens navn
        { // Start på testen
            Assert.False(_service.TildelMedarbejder(10, 3, 0).Ok); // Jonas er på ferie 9.-11. december
        } // Slut på testen

        [Fact] // US2: kun administrator og kun medarbejdere
        public void US2_Kunde_kan_ikke_tildeles_og_kun_admin_maa_tildele() // Testens navn
        { // Start på testen
            Assert.False(_service.TildelMedarbejder(12, 4, 0).Ok); // En kunde er ikke en medarbejder
            Assert.False(_service.TildelMedarbejder(12, 1, administratorId: 2).Ok); // Emma er ikke administrator
            Assert.False(_service.TildelMedarbejder(999, 1, 0).Ok); // Vagten findes ikke
            Assert.Empty(_db.Tildelinger); // Intet blev gemt
        } // Slut på testen

        [Fact] // US3: hovedscenariet
        public void US3_Naar_admin_fjerner_angivet_medarbejder_saa_fjernes_medarbejderen_fra_vagten() // Testens navn
        { // Start på testen
            _service.TildelMedarbejder(12, 1, 0); // Givet at Mikkel står på vagten
            _service.TildelMedarbejder(12, 2, 0); // og Emma også
            TildelingResultat r = _service.FjernMedarbejder(12, 1); // Når administratoren fjerner Mikkel
            Assert.True(r.Ok); // Det lykkedes
            Assert.False(StaarPaa(12, 1)); // Så er Mikkel fjernet
            Assert.True(StaarPaa(12, 2)); // Og Emma står der stadig
        } // Slut på testen

        [Fact] // US3: medarbejderen står ikke på vagten
        public void US3_Fejl_hvis_medarbejderen_ikke_staar_paa_vagten() // Testens navn
        { // Start på testen
            Assert.False(_service.FjernMedarbejder(12, 1).Ok); // Mikkel står ikke på vagten
            Assert.False(_service.FjernMedarbejder(999, 1).Ok); // Vagten findes ikke
        } // Slut på testen

        [Fact] // US3: planen kan ændres
        public void US3_Efter_fjernelse_kan_en_anden_tildeles() // Testens navn
        { // Start på testen
            _service.TildelMedarbejder(10, 1, 0); // Firmafesten er fuld med Mikkel
            _service.FjernMedarbejder(10, 1); // Mikkel kan ikke komme og fjernes
            Assert.True(_service.TildelMedarbejder(10, 2, 0).Ok); // Emma kan nu sættes på
        } // Slut på testen
    } // Slut på klassen
} // Slut på navnerummet
