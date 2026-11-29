// Udviklet af Ahmad Jakob Meshal (US2)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Administrator fra klassediagrammet. Den bygger oven på holdets Bruger (hvor ErLeder = 1).
    public class Administrator // Klassen der beskriver administratoren
    { // Start på klassen
        public Bruger Bruger { get; set; } = new Bruger(); // Holdets bruger-objekt

        public int Id => Bruger.BrugerId; // Administratorens nummer
        public string Navn => Bruger.Navn; // Administratorens navn
        public string Email => Bruger.Email; // Administratorens email

        public Vagttildeling TildelVagt(Vagtopgave opgave, Medarbejder medarbejder) // Metode fra klassediagrammet (US2)
        { // Start på metoden
            if (opgave.HarMedarbejder(medarbejder.Id)) // Står medarbejderen allerede på opgaven?
            { // Start på if
                throw new InvalidOperationException($"{medarbejder.Navn} står allerede på denne vagt."); // Stop med en forklaring
            } // Slut på if

            if (opgave.ErFuldtBemandet()) // Er opgaven allerede fuldt bemandet?
            { // Start på if
                throw new InvalidOperationException($"Vagten er allerede fuldt bemandet ({opgave.AntalMedarbejdere} af {opgave.AntalMedarbejdere})."); // Stop med en forklaring
            } // Slut på if

            if (!medarbejder.ErLedig(opgave.Starttid, opgave.Sluttid)) // Er medarbejderen optaget, på ferie eller fri?
            { // Start på if
                throw new InvalidOperationException($"{medarbejder.Navn} er ikke ledig i tidsrummet (anden vagt, fridag eller ferie)."); // Stop med en forklaring
            } // Slut på if

            Vagttildeling tildeling = new Vagttildeling // Laver den nye tildeling
            { // Start på objektet
                VagtopgaveId = opgave.Id, // Hvilken opgave
                Vagtopgave = opgave, // Selve opgaven
                MedarbejderId = medarbejder.Id, // Hvilken medarbejder
                Medarbejder = medarbejder, // Selve medarbejderen
                AdministratorId = Id, // Administratoren der laver tildelingen
                Tildelingsdato = DateTime.Now, // Tidspunktet lige nu
                Status = Vagttildeling.StatusAktiv // Tildelingen er aktiv fra start
            }; // Slut på objektet

            opgave.Tildelinger.Add(tildeling); // Opgaven kender nu den nye tildeling
            medarbejder.Tildelinger.Add(tildeling); // Medarbejderen kender nu den nye tildeling
            return tildeling; // Sender tildelingen tilbage, så den kan gemmes
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
