using System;


namespace VagtLib
{

    public class Vagt
    {
        //properties
        public int VagtId { get; set; }
        public DateTime Dato { get; set; }
        public DateTime StartTid { get; set; }
        public DateTime SlutTid { get; set; }
        public string Adresse { get; set; }
        public string KundensOpgaveBeskrivelse { get; set; }
        public string Virksomhed { get; set; }
        public string LSSBeskrivelse { get; set; }

        public string Krav { get; set; }
        public int AntalMedarbejder { get; set; }
        public bool Arkiveret { get; set; } // US5/US19 (Ahmad Jakob Meshal): sand når vagten er arkiveret i stedet for slettet
        public Vagt()
        {
        }

        // Konstrutør til oprettelse af en ny vagt
        public Vagt(DateTime dato, DateTime startTid, DateTime slutTid, string adresse, string kundensOpgaveBeskrivelse, string virksomhed, string lSSBeskrivelse, string krav, int antalMedarbejder)
        {
            //tildeling af værdier 
            Dato = dato;
            StartTid = startTid;
            SlutTid = slutTid;
            Adresse = adresse;
            KundensOpgaveBeskrivelse = kundensOpgaveBeskrivelse;
            Virksomhed = virksomhed; 
            LSSBeskrivelse = lSSBeskrivelse;
            Krav = krav;
            AntalMedarbejder = antalMedarbejder;
        }
        // Konstruktør til hentning af en eksisterende vagt 
        public Vagt(int vagtId, DateTime dato ,DateTime startTid, DateTime slutTid, string adresse, string kundensOpgaveBeskrivelse, string virksomhed, string lSSBeskrivelse, string krav, int antalMedarbejder)
        {
            VagtId = vagtId;
            Dato = dato;
            StartTid = startTid;
            SlutTid = slutTid;
            Adresse = adresse;
            KundensOpgaveBeskrivelse = kundensOpgaveBeskrivelse;
            Virksomhed = virksomhed;
            LSSBeskrivelse = lSSBeskrivelse;
            Krav = krav;
            AntalMedarbejder = antalMedarbejder;
        }

    }
}

