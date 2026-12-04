namespace VagtLib
{
    // De to slags brugere en administrator kan oprette
    public enum Brugertype
    {
        Medarbejder,
        Kunde
    }

    // Reglerne for at oprette kunder og medarbejdere.
    // Selve gemningen sker i holdets BrugerRepo (Opret).
    public class BrugerService
    {
        private readonly IBrugerRepo _brugerRepo;

        public BrugerService(IBrugerRepo brugerRepo)
        {
            _brugerRepo = brugerRepo;
        }

        // Kaster InvalidOperationException med en forklaring, hvis en regel bliver brudt
        public Bruger Opret(Bruger bruger, Brugertype type, int administratorId)
        {
            Bruger? administrator = _brugerRepo.GetById(administratorId);
            if (administrator == null || !administrator.ErLeder)
            {
                throw new InvalidOperationException("Kun en administrator kan oprette brugere.");
            }

            bruger.Navn = bruger.Navn.Trim();
            bruger.Email = bruger.Email.Trim();
            bruger.Telefonnummer = bruger.Telefonnummer.Trim();
            bruger.Brugernavn = bruger.Brugernavn.Trim();

            // Databasen skelner ikke mellem store og små bogstaver ved login, så det gør vi heller ikke her
            bool optaget = _brugerRepo.GetAll().Any(b => string.Equals(b.Brugernavn.Trim(), bruger.Brugernavn, StringComparison.OrdinalIgnoreCase));
            if (optaget)
            {
                throw new InvalidOperationException($"Brugernavnet \"{bruger.Brugernavn}\" er allerede i brug.");
            }

            // Rollen bestemmes her, så der aldrig kan oprettes en administrator ad denne vej
            bruger.ErLeder = false;
            bruger.ErMedarbejder = type == Brugertype.Medarbejder;
            bruger.ErKunde = type == Brugertype.Kunde;

            _brugerRepo.Opret(bruger);
            return bruger;
        }
    }
}
