using System.Collections.Generic;

namespace VagtLib
{
    // Tilføjet af Sofyane Amrhar: US9 (medarbejder feedback fra kunde)
    public interface IFeedbackRepo
    {
        void Add(Feedback feedback);
        List<Feedback> GetByVagtRapportId(int vagtRapportId);
    }
}