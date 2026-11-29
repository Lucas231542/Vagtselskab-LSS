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
    } // Slut på klassen
} // Slut på navnerummet
