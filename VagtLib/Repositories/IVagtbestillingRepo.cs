// Udviklet af Ahmad Jakob Meshal (US21)
namespace VagtLib // Samme navnerum som holdets klasser
{ // Start på navnerummet
    // Kontrakt for at hente, bekræfte og afvise kundernes bestillinger.
    public interface IVagtbestillingRepo // Interfacet som VagtbestillingRepo følger
    { // Start på interfacet
        List<Vagtbestilling> HentAfventende(); // US21: alle bestillinger med status Afventer
        bool Bekraeft(int bestillingId, int administratorId); // US21: sæt status til Bekræftet og send bekræftelsen
        bool Afvis(int bestillingId); // US21: sæt status til Annulleret
        int OpretForKunde(int kundeId, Vagt vagt); // US4: kunden bestiller en ny vagt (giver bestillingens nummer tilbage)
        bool Annuller(int bestillingId); // US5: kunden annullerer sin bestilling, og vagten bliver arkiveret
    } // Slut på interfacet
} // Slut på navnerummet
