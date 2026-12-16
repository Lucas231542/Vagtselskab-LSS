// Tests af tallene og listerne på de tre dashboards: Givet / Når / Så.
using VagtLib;

namespace VagtLib.Tests
{
    public class OverblikTests
    {
        private static readonly DateTime Nu = new(2026, 12, 3, 12, 0, 0);

        // Vagt der starter et antal timer fra nu og varer 8 timer
        private static Vagtopgave Vagt(int id, int timerFraNu, int pladser, params int[] medarbejdere)
        {
            Vagtopgave o = new() { Vagt = new Vagt { VagtId = id, StartTid = Nu.AddHours(timerFraNu), SlutTid = Nu.AddHours(timerFraNu + 8), AntalMedarbejder = pladser } };
            foreach (int m in medarbejdere) o.Tildelinger.Add(new Vagttildeling { MedarbejderId = m });
            return o;
        }

        private static void Rapport(Vagtopgave o, int brugerId, int timerFraNu = -1) => o.Rapporter.Add(new Rapportvisning { VagtRapport = new VagtRapport { BrugerId = brugerId }, OprettetTidspunkt = Nu.AddHours(timerFraNu), Vagtopgave = o, ErGodkendt = true });

        private static Vagtbestilling Bestilling(bool bekraeftet, string status = Vagtbestilling.StatusAfventer) => new() { Status = status, Bekræftelse = bekraeftet ? new Bekræftelse { Afsendelsesdato = Nu } : null };

        private static AdminOverblik Admin(params Vagtopgave[] o) => new(o.ToList(), new(), Nu);

        [Fact]
        public void Admin_ser_kun_kommende_vagter_der_mangler_folk_med_den_foerste_oeverst()
        {
            AdminOverblik a = Admin(Vagt(1, 50, 3, 7), Vagt(2, 10, 1), Vagt(3, 20, 1, 7), Vagt(4, -50, 5));
            Assert.Equal(new[] { 2, 1 }, a.ManglerBemanding.Select(o => o.Id));
            Assert.Equal(3, a.LedigePladser); // 1 + 2
        }

        [Fact]
        public void Admin_ser_vagter_de_naeste_syv_dage_ogsaa_den_der_er_i_gang()
        {
            AdminOverblik a = Admin(Vagt(1, -2, 1), Vagt(2, 24, 1), Vagt(3, 8 * 24, 1), Vagt(4, -20, 1));
            Assert.Equal(new[] { 1, 2 }, a.NaesteSyvDage.Select(o => o.Id));
        }

        [Fact]
        public void Admin_ser_afsluttede_vagter_uden_rapport_men_ikke_ubemandede()
        {
            Vagtopgave medRapport = Vagt(1, -20, 1, 7);
            Rapport(medRapport, 7);
            AdminOverblik a = Admin(medRapport, Vagt(2, -30, 1, 7), Vagt(3, -40, 1), Vagt(4, 5, 1, 7));
            Assert.Equal(new[] { 2 }, a.ManglerRapport.Select(o => o.Id));
        }

        [Fact]
        public void Admin_ser_hver_ubekraeftet_bestilling_en_gang_og_ikke_annullerede()
        {
            Vagtbestilling afventer = Bestilling(false);
            Vagtopgave a = Vagt(1, 5, 1), b = Vagt(2, 6, 1), c = Vagt(3, 7, 1), d = Vagt(4, 8, 1);
            a.Vagtbestilling = b.Vagtbestilling = afventer; // Samme bestilling på to vagter
            c.Vagtbestilling = Bestilling(true);
            d.Vagtbestilling = Bestilling(false, Vagtbestilling.StatusAnnulleret);
            Assert.Same(afventer, Assert.Single(Admin(a, b, c, d).AfventerBekraeftelse));
        }

        [Fact]
        public void Admin_ser_fravaer_nu_og_de_naeste_14_dage_men_ikke_annulleret()
        {
            Medarbejder m = new();
            m.Fravær.Add(new Fravær { Id = 1, Startdato = new(2026, 12, 1), Slutdato = new(2026, 12, 3) }); // Slutter i dag
            m.Fravær.Add(new Fravær { Id = 2, Startdato = new(2026, 12, 17), Slutdato = new(2026, 12, 20) }); // Om 14 dage
            m.Fravær.Add(new Fravær { Id = 3, Startdato = new(2026, 12, 18), Slutdato = new(2026, 12, 20) }); // For langt ude
            m.Fravær.Add(new Fravær { Id = 4, Startdato = new(2026, 12, 1), Slutdato = new(2026, 12, 2) }); // Slut
            m.Fravær.Add(new Fravær { Id = 5, Startdato = new(2026, 12, 4), Slutdato = new(2026, 12, 4), Status = Fravær.StatusAnnulleret });
            AdminOverblik a = new(new(), new() { m }, Nu);
            Assert.Equal(new[] { 1, 2 }, a.Fravær.Select(x => x.Fravær.Id));
        }

        [Fact]
        public void Medarbejder_ser_kun_egne_vagter_og_timer()
        {
            MedarbejderOverblik m = new(7, new() { Vagt(1, 50, 2, 7, 8), Vagt(2, 5, 1, 7), Vagt(3, 1, 1, 8), Vagt(4, 31 * 24, 1, 7) }, new(), Nu);
            Assert.Equal(new[] { 2, 1, 4 }, m.Kommende.Select(o => o.Id));
            Assert.Equal(2, m.Naeste!.Id);
            Assert.Equal(16, m.TimerNaeste30Dage); // Vagt 4 ligger mere end 30 dage ude
        }

        [Fact]
        public void Medarbejder_mangler_stadig_rapport_selvom_en_kollega_har_skrevet()
        {
            Vagtopgave kollega = Vagt(1, -20, 2, 7, 8), egen = Vagt(2, -40, 1, 7);
            Rapport(kollega, 8);
            Rapport(egen, 7);
            MedarbejderOverblik m = new(7, new() { kollega, egen }, new(), Nu);
            Assert.Equal(new[] { 1 }, m.ManglerRapport.Select(o => o.Id));
        }

        [Fact]
        public void Kunde_ser_kommende_vagter_afventende_og_nyeste_rapport_foerst()
        {
            Vagtopgave a = Vagt(1, 30, 1), b = Vagt(2, 10, 1), gammel = Vagt(3, -30, 1);
            a.Vagtbestilling = Bestilling(true);
            b.Vagtbestilling = Bestilling(false);
            Rapport(gammel, 7, -20);
            Rapport(gammel, 8, -10);
            // US8 og US21 (Ahmad Jakob Meshal): det her må kunden ikke se på sit overblik
            Rapport(gammel, 9); // En tredje rapport
            gammel.Rapporter[2].ErGodkendt = false; // Admin har ikke godkendt den
            Vagtopgave afvist = Vagt(4, 5, 1); // En vagt før de andre
            afvist.Vagtbestilling = Bestilling(false, Vagtbestilling.StatusAnnulleret); // LSS har afvist bestillingen
            KundeOverblik k = new(new() { a, b, gammel, afvist }, Nu);
            Assert.Equal(2, k.Naeste!.Id);
            Assert.Equal(1, k.AfventerBekraeftelse);
            Assert.Equal(new[] { 8, 7 }, k.Rapporter.Select(r => r.VagtRapport.BrugerId));
        }

        [Fact]
        public void Tomme_lister_giver_et_tomt_overblik()
        {
            Assert.Equal(0, Admin().LedigePladser);
            Assert.Null(new MedarbejderOverblik(7, new(), new(), Nu).Naeste);
            Assert.Null(new KundeOverblik(new(), Nu).Naeste);
        }
    }
}
