// Udviklet af Ahmad Jakob Meshal
using System.Globalization; // CultureInfo (sprog og datoformat)

namespace Razor.Vagtselskab // Samme navnerum som de andre sider
{ // Start på navnerummet
    // Dansk formaterer datoer og klokkeslæt på dansk på de nye sider,
    // uden at ændre sproget for holdets egne sider.
    public static class Dansk // Statisk klasse med hjælpemetoder
    { // Start på klassen
        private static readonly CultureInfo Kultur = CultureInfo.GetCultureInfo("da-DK"); // Dansk sprog

        public static string Dato(DateTime tid, string format) => tid.ToString(format, Kultur); // F.eks. "lørdag 14. november 2026"
        public static string Klokken(DateTime tid) => tid.ToString("HH':'mm", Kultur); // F.eks. "22:00"

        public static string OmTid(DateTime tid) // F.eks. "i morgen" eller "om 3 dage"
        { // Start på metoden
            if (tid <= DateTime.Now) return "i gang nu"; // Vagten er startet
            int dage = (tid.Date - DateTime.Today).Days; // Antal dage til vagten
            return dage == 0 ? "i dag" : dage == 1 ? "i morgen" : $"om {dage} dage"; // Teksten
        } // Slut på metoden

        public static string Periode(VagtLib.Fravær f) // F.eks. "9. dec – 11. dec"
        { // Start på metoden
            string start = Dato(f.Startdato.ToDateTime(TimeOnly.MinValue), "d. MMM").TrimEnd('.'); // Første dag
            string slut = Dato(f.Slutdato.ToDateTime(TimeOnly.MinValue), "d. MMM").TrimEnd('.'); // Sidste dag
            return f.Startdato == f.Slutdato ? start : $"{start} – {slut}"; // Én dag eller en periode
        } // Slut på metoden
    } // Slut på klassen
} // Slut på navnerummet
