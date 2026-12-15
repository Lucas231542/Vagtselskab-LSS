using System;
using System.Collections.Generic;
using System.Text;

namespace VagtLib
{
    public interface IVagtRapportRepo
    {

            public List<VagtRapport> GetAllVagtRapport();

            public VagtRapport GetVagtRapportById(int vagtRapportId);
            public void CreateVagtRapport(VagtRapport vagtRapport);
            public void UpdateVagtRapport(VagtRapport vagtRapport);
            public void DeleteVagtRapport(int vagtRapportId);
            
            // Tilføjet af Sofyane Amrhar: US11
            public List<RapportOversigt>GetAllRapportOversigt();
            
            RapportOversigt GetRapportOversigtById(int rapportOversigtId);
            void MarkRapportSomLaest(int vagtRapportId);

            // Tilføjet af Ahmad Jakob Meshal: US8 (admin godkender rapporten, så kunden kan se den)
            void GodkendRapport(int vagtRapportId);

    }
}
