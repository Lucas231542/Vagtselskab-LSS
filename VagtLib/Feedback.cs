namespace VagtLib
{
    // Tilføjet af Sofyane Amrhar: US9 (medarbejder feedback fra kunde)
    public class Feedback
    {
        public int FeedbackId { get; set; }
        public int VagtRapportId { get; set; }
        public int BrugerId { get; set; }
        public string Tekst { get; set; }
        public DateTime OprettetTidspunkt { get; set; }
    }
}