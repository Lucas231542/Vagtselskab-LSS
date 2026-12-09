// Udviklet af Ahmad Jakob Meshal (US8)
namespace VagtLib // Klassen ligger i samme navnerum som holdets klasser
{ // Start på navnerummet
    // Bekræftelse fra klassediagrammet: LSS bekræfter kundens bestilling.
    // Først når den er sendt, må kunden se hvilke medarbejdere der kommer.
    public class Bekræftelse // Klassen der beskriver en bekræftelse
    { // Start på klassen
        public int Id { get; set; } // Bekræftelsens nummer
        public DateTime? Afsendelsesdato { get; set; } // Hvornår den blev sendt (tom hvis ikke sendt endnu)
        public int VagtbestillingId { get; set; } // Hvilken bestilling den hører til
        public int AdministratorId { get; set; } // Hvilken administrator der sendte den

        public bool ErSendt => Afsendelsesdato != null; // Sand hvis bekræftelsen er sendt

        public void Send() // Metode fra klassediagrammet
        { // Start på metoden
            Afsendelsesdato = DateTime.Now; // Gemmer tidspunktet for afsendelsen
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
