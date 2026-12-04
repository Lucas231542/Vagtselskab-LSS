// Tests af at administratoren kan oprette kunder og medarbejdere: Givet / Når / Så.
using VagtLib;

namespace VagtLib.Tests
{
    public class BrugerServiceTests
    {
        private readonly FalskDatabase _db = new();
        private readonly BrugerService _service;

        public BrugerServiceTests()
        {
            _service = new BrugerService(new FalskBrugerRepo(_db));
            _db.Brugere[1] = new Bruger { BrugerId = 1, Navn = "Lars Jensen", Brugernavn = "larsj", ErLeder = true };
            _db.Brugere[2] = new Bruger { BrugerId = 2, Navn = "Emma Nielsen", Brugernavn = "emman", ErMedarbejder = true };
        }

        private static Bruger Ny(string brugernavn) => new Bruger { BrugerId = 50, Navn = " Test Person ", Email = "test@lss.dk", Telefonnummer = "12345678", Brugernavn = brugernavn, Adgangskode = "hemmelig1" };

        [Fact]
        public void Administrator_opretter_medarbejder()
        {
            _service.Opret(Ny("testp"), Brugertype.Medarbejder, 1);
            Bruger gemt = _db.Brugere[50];
            Assert.True(gemt.ErMedarbejder);
            Assert.False(gemt.ErKunde);
            Assert.Equal("Test Person", gemt.Navn); // Mellemrum i enderne fjernes
        }

        [Fact]
        public void Administrator_opretter_kunde()
        {
            _service.Opret(Ny("testk"), Brugertype.Kunde, 1);
            Assert.True(_db.Brugere[50].ErKunde);
            Assert.False(_db.Brugere[50].ErMedarbejder);
        }

        [Fact]
        public void Ny_bruger_bliver_aldrig_administrator()
        {
            Bruger bruger = Ny("testp");
            bruger.ErLeder = true;
            _service.Opret(bruger, Brugertype.Medarbejder, 1);
            Assert.False(_db.Brugere[50].ErLeder);
        }

        [Theory]
        [InlineData("emman")]
        [InlineData(" EmmaN ")]
        public void Brugernavn_der_er_i_brug_afvises(string brugernavn)
        {
            Assert.Throws<InvalidOperationException>(() => _service.Opret(Ny(brugernavn), Brugertype.Kunde, 1));
            Assert.Equal(2, _db.Brugere.Count);
        }

        [Theory]
        [InlineData(2)] // En medarbejder
        [InlineData(99)] // Findes ikke
        public void Kun_administrator_kan_oprette(int brugerId)
        {
            Assert.Throws<InvalidOperationException>(() => _service.Opret(Ny("testp"), Brugertype.Medarbejder, brugerId));
            Assert.Equal(2, _db.Brugere.Count);
        }
    }
}
