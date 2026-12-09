// Udviklet af Ahmad Jakob Meshal (US2 og US3)
namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Kontrakt for at gemme og fjerne vagttildelinger (rækker i holdets tabel Tilmelding).
    public interface IVagttildelingRepo // Interfacet som VagttildelingRepo følger
    { // Start på interfacet
        void Opret(Vagttildeling tildeling); // US2: gem en ny tildeling
        bool Fjern(int tildelingId); // US3: fjern en tildeling (sand hvis den fandtes)
    } // Slut på interfacet
} // Slut på navnerummet
