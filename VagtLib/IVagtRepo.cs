using System;
using System.Collections.Generic;
using System.Text;

namespace VagtLib
{
    public interface IVagtRepo
    {
        public int Add(Vagt vagt);
        public void Update(Vagt vagt);
        public void Delete(int vagtId);
        public Vagt GetById(int vagtId);
        // Tilføjet af Sofyane Amrhar: US10 (vagter pr. virksomhed)
        public Dictionary<string, int> GetAntalVagterPrVirksomhed(DateTime fra, DateTime til);

    }
}
