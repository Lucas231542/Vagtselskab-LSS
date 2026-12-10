using System.Data.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace VagtLib
{
    public interface IBrugerRepo
    {
        public Bruger LavBruger(DbDataReader r);
        List<Bruger> GetAll();
        Bruger? GetById(int brugerId);
        Bruger? Login(string brugernavn, string adgangskode);
        void Opret(Bruger bruger);
        void Update(Bruger bruger);
        void Delete(int brugerId);


    }
}
