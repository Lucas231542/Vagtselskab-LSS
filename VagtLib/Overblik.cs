namespace VagtLib
{
    // De tre klasser regner det ud, som hver rolle ser på sit dashboard.
    // "nu" gives med, så beregningerne kan testes uden at afhænge af uret.

    public class AdminOverblik
    {
        public List<Vagtopgave> ManglerBemanding { get; } // Kommende vagter med ledige pladser, første vagt øverst
        public int LedigePladser { get; }
        public List<Vagtopgave> NaesteSyvDage { get; }
        public List<Vagtopgave> ManglerRapport { get; } // Afsluttede vagter uden rapport, nyeste øverst
        public List<Vagtbestilling> AfventerBekraeftelse { get; } // Bestillinger LSS ikke har bekræftet
        public List<Rapportvisning> NyesteRapporter { get; }
        public List<(Medarbejder Medarbejder, Fravær Fravær)> Fravær { get; } // Igangværende og de næste 14 dage

        public AdminOverblik(List<Vagtopgave> opgaver, List<Medarbejder> medarbejdere, DateTime nu)
        {
            List<Vagtopgave> kommende = opgaver.Where(o => o.Sluttid >= nu).OrderBy(o => o.Starttid).ToList();
            ManglerBemanding = kommende.Where(o => !o.ErFuldtBemandet()).ToList();
            LedigePladser = ManglerBemanding.Sum(o => o.Mangler);
            NaesteSyvDage = kommende.Where(o => o.Starttid < nu.AddDays(7)).ToList();

            // En vagt uden medarbejdere har ingen til at skrive rapporten
            ManglerRapport = opgaver.Where(o => o.Sluttid < nu && o.Rapporter.Count == 0 && o.AktiveTildelinger.Count > 0)
                .OrderByDescending(o => o.Sluttid).ToList();

            AfventerBekraeftelse = opgaver.Select(o => o.Vagtbestilling).OfType<Vagtbestilling>()
                .Distinct()
                .Where(b => !b.ErBekræftet && b.Status != Vagtbestilling.StatusAnnulleret)
                .OrderBy(b => b.Bestillingsdato).ToList();

            NyesteRapporter = opgaver.SelectMany(o => o.Rapporter).OrderByDescending(r => r.OprettetTidspunkt).ToList();

            DateOnly idag = DateOnly.FromDateTime(nu);
            Fravær = medarbejdere.SelectMany(m => m.Fravær.Select(f => (m, f)))
                .Where(x => x.f.ErGældende && x.f.Slutdato >= idag && x.f.Startdato <= idag.AddDays(14))
                .OrderBy(x => x.f.Startdato).ToList();
        }
    }

    public class MedarbejderOverblik
    {
        public List<Vagtopgave> Kommende { get; }
        public Vagtopgave? Naeste { get; }
        public double TimerNaeste30Dage { get; }
        public List<Vagtopgave> ManglerRapport { get; } // Egne afsluttede vagter, hvor medarbejderen ikke har skrevet rapport
        public List<Fravær> Fravær { get; }

        public MedarbejderOverblik(int medarbejderId, List<Vagtopgave> opgaver, List<Fravær> fravær, DateTime nu)
        {
            List<Vagtopgave> egne = opgaver.Where(o => o.HarMedarbejder(medarbejderId)).OrderBy(o => o.Starttid).ToList();
            Kommende = egne.Where(o => o.Sluttid >= nu).ToList();
            Naeste = Kommende.FirstOrDefault();
            TimerNaeste30Dage = Kommende.Where(o => o.Starttid < nu.AddDays(30)).Sum(o => (o.Sluttid - o.Starttid).TotalHours);
            ManglerRapport = egne.Where(o => o.Sluttid < nu && !o.Rapporter.Any(r => r.VagtRapport.BrugerId == medarbejderId))
                .OrderByDescending(o => o.Sluttid).ToList();

            DateOnly idag = DateOnly.FromDateTime(nu);
            Fravær = fravær.Where(f => f.ErGældende && f.Slutdato >= idag).OrderBy(f => f.Startdato).ToList();
        }
    }

    public class KundeOverblik
    {
        public List<Vagtopgave> Kommende { get; }
        public Vagtopgave? Naeste { get; }
        public int AfventerBekraeftelse { get; } // Kommende vagter LSS ikke har bekræftet
        public List<Rapportvisning> Rapporter { get; } // Nyeste øverst

        public KundeOverblik(List<Vagtopgave> opgaver, DateTime nu)
        {
            // US5: arkiverede vagter tæller ikke med. US21: afviste bestillinger tæller heller ikke med (Ahmad Jakob Meshal)
            Kommende = opgaver.Where(o => o.Sluttid >= nu && !o.ErArkiveret && o.Vagtbestilling?.Status != Vagtbestilling.StatusAnnulleret).OrderBy(o => o.Starttid).ToList();
            Naeste = Kommende.FirstOrDefault();
            AfventerBekraeftelse = Kommende.Count(o => o.Vagtbestilling?.ErBekræftet != true);
            // US8: kunden ser kun rapporter, som admin har godkendt (Ahmad Jakob Meshal)
            Rapporter = opgaver.SelectMany(o => o.Rapporter).Where(r => r.ErGodkendt).OrderByDescending(r => r.OprettetTidspunkt).ToList();
        }
    }
}
