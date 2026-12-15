// Udviklet af Ahmad Jakob Meshal
// Falske repos til testene: de gemmer alt i lister i hukommelsen i stedet for i databasen.
using System.Data.Common; // Kun fordi holdets IBrugerRepo bruger DbDataReader
using VagtLib; // Klasserne der testes

namespace VagtLib.Tests // Navnerum for testene
{ // Start på navnerummet
    public class FalskDatabase // Fælles "database" som alle de falske repos deler
    { // Start på klassen
        public Dictionary<int, Vagt> Vagter { get; } = new(); // Holdets vagter efter id
        public Dictionary<int, Bruger> Brugere { get; } = new(); // Holdets brugere efter id
        public List<Vagttildeling> Tildelinger { get; } = new(); // Rækkerne i Tilmelding
        public List<Fravær> Fravær { get; } = new(); // Rækkerne i Fravaer
    } // Slut på klassen

    public class FalskVagtopgaveRepo : IVagtopgaveRepo // Falsk udgave af VagtopgaveRepo
    { // Start på klassen
        private readonly FalskDatabase _db; // Den fælles falske database
        public FalskVagtopgaveRepo(FalskDatabase db) { _db = db; } // Konstruktør

        public Vagtopgave? HentMedId(int vagtId) // Bygger opgaven ligesom det rigtige repo
        { // Start på metoden
            if (!_db.Vagter.TryGetValue(vagtId, out Vagt? vagt)) return null; // Findes vagten ikke, gives null
            Vagtopgave opgave = new Vagtopgave { Vagt = vagt }; // Pakker holdets vagt ind
            foreach (Vagttildeling t in _db.Tildelinger.Where(t => t.VagtopgaveId == vagtId)) // Tildelingerne på vagten
            { // Start på løkken
                opgave.Tildelinger.Add(new Vagttildeling { Id = t.Id, VagtopgaveId = vagtId, Vagtopgave = opgave, MedarbejderId = t.MedarbejderId, Medarbejder = new Medarbejder { Bruger = _db.Brugere[t.MedarbejderId] }, Status = t.Status }); // Kopi med medarbejder
            } // Slut på løkken
            return opgave; // Sender opgaven tilbage
        } // Slut på metoden

        public List<Vagtopgave> HentAlle() => _db.Vagter.Keys.Select(id => HentMedId(id)!).Where(o => !o.ErArkiveret).ToList(); // Alle opgaver, der ikke er arkiveret
        public List<Vagtopgave> HentArkiverede() => _db.Vagter.Keys.Select(id => HentMedId(id)!).Where(o => o.ErArkiveret).ToList(); // US19: kun de arkiverede
        public void SaetArkiveret(int vagtId, bool arkiveret) => _db.Vagter[vagtId].Arkiveret = arkiveret; // US19: arkiver eller gendan
        public List<Vagtopgave> HentForKunde(int kundeId) => HentAlle().Where(o => o.Vagtbestilling?.KundeId == kundeId).ToList(); // Kun kundens
    } // Slut på klassen

    public class FalskMedarbejderRepo : IMedarbejderRepo // Falsk udgave af MedarbejderRepo
    { // Start på klassen
        private readonly FalskDatabase _db; // Den fælles falske database
        public FalskMedarbejderRepo(FalskDatabase db) { _db = db; } // Konstruktør

        public Medarbejder? HentMedId(int id) // Bygger medarbejderen ligesom det rigtige repo
        { // Start på metoden
            if (!_db.Brugere.TryGetValue(id, out Bruger? b) || !b.ErMedarbejder) return null; // Kun rigtige medarbejdere
            Medarbejder m = new Medarbejder { Bruger = b }; // Pakker holdets bruger ind
            foreach (Vagttildeling t in _db.Tildelinger.Where(t => t.MedarbejderId == id && t.ErAktiv)) // Aktive tildelinger
            { // Start på løkken
                m.Tildelinger.Add(new Vagttildeling { Id = t.Id, MedarbejderId = id, VagtopgaveId = t.VagtopgaveId, Vagtopgave = new Vagtopgave { Vagt = _db.Vagter[t.VagtopgaveId] }, Status = t.Status }); // Med vagtens tidsrum
            } // Slut på løkken
            m.Fravær.AddRange(_db.Fravær.Where(f => f.MedarbejderId == id)); // Medarbejderens fravær
            return m; // Sender medarbejderen tilbage
        } // Slut på metoden

        public List<Medarbejder> HentAlle() => _db.Brugere.Values.Where(b => b.ErMedarbejder).Select(b => HentMedId(b.BrugerId)!).ToList(); // Alle medarbejdere
    } // Slut på klassen

    public class FalskVagttildelingRepo : IVagttildelingRepo // Falsk udgave af VagttildelingRepo
    { // Start på klassen
        private readonly FalskDatabase _db; // Den fælles falske database
        public FalskVagttildelingRepo(FalskDatabase db) { _db = db; } // Konstruktør

        public void Opret(Vagttildeling tildeling) // Gemmer en tildeling
        { // Start på metoden
            tildeling.Id = _db.Tildelinger.Count == 0 ? 1 : _db.Tildelinger.Max(t => t.Id) + 1; // Næste ledige id
            _db.Tildelinger.Add(tildeling); // Lægger den i listen
        } // Slut på metoden

        public bool Fjern(int tildelingId) => _db.Tildelinger.RemoveAll(t => t.Id == tildelingId) > 0; // Sletter og siger om noget blev slettet
    } // Slut på klassen

    public class FalskBrugerRepo : IBrugerRepo // Falsk udgave af holdets BrugerRepo
    { // Start på klassen
        private readonly FalskDatabase _db; // Den fælles falske database
        public FalskBrugerRepo(FalskDatabase db) { _db = db; } // Konstruktør

        public Bruger? GetById(int brugerId) => _db.Brugere.TryGetValue(brugerId, out Bruger? b) ? b : null; // Den eneste metode servicen bruger
        public List<Bruger> GetAll() => _db.Brugere.Values.ToList(); // Bruges ikke i testene
        public Bruger? Login(string brugernavn, string adgangskode) => null; // Bruges ikke i testene
        public void Opret(Bruger bruger) => _db.Brugere[bruger.BrugerId] = bruger; // Bruges ikke i testene
        public void Update(Bruger bruger) => _db.Brugere[bruger.BrugerId] = bruger; // Bruges ikke i testene
        public void Delete(int brugerId) => _db.Brugere.Remove(brugerId); // US15: holdets nye metode (bruges ikke i testene)
        public Bruger LavBruger(DbDataReader r) => throw new NotSupportedException(); // Bruges ikke i testene
    } // Slut på klassen
} // Slut på navnerummet
