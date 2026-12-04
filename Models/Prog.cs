
namespace ProjektHAckaton.Models;

public class Prog
{
    public double? WartoscGraniczna { get; set; }
    public string Poziom { get; set; } = "";
    public string Rada { get; set; } = "";
    public string Zrodlo { get; set; } = "";
    public string Jednostka { get; set; } = "";
}

public static class Progi
{
    // PM10 – WHO 2021, wytyczne dobowe
    public static Prog? OcenPm10(double? wartosc)
    {
        if (wartosc == null) return null;

        if (wartosc <= 45)
            return new Prog
            {
                WartoscGraniczna = 45,
                Poziom = "Dobry",
                Rada = "Możesz normalnie przebywać na zewnątrz.",
                Zrodlo = "WHO 2021",
                Jednostka = "µg/m³"
            };

        if (wartosc <= 75)
            return new Prog
            {
                WartoscGraniczna = 75,
                Poziom = "Umiarkowany",
                Rada = "Ogranicz intensywny wysiłek na zewnątrz.",
                Zrodlo = "WHO 2021 – cel pośredni",
                Jednostka = "µg/m³"
            };

        return new Prog
        {
            WartoscGraniczna = null,
            Poziom = "Zły",
            Rada = "Ogranicz długie przebywanie na zewnątrz.",
            Zrodlo = "WHO 2021",
            Jednostka = "µg/m³"
        };
    }

    // PM2.5 – WHO 2021
    public static Prog? OcenPm25(double? wartosc)
    {
        if (wartosc == null) return null;

        if (wartosc <= 15)
            return new Prog
            {
                WartoscGraniczna = 15,
                Poziom = "Dobry",
                Rada = "Możesz normalnie przebywać na zewnątrz.",
                Zrodlo = "WHO 2021",
                Jednostka = "µg/m³"
            };

        if (wartosc <= 25)
            return new Prog
            {
                WartoscGraniczna = 25,
                Poziom = "Umiarkowany",
                Rada = "Ogranicz intensywny wysiłek na zewnątrz.",
                Zrodlo = "WHO 2021 – cel pośredni",
                Jednostka = "µg/m³"
            };

        return new Prog
        {
            WartoscGraniczna = null,
            Poziom = "Zły",
            Rada = "Ogranicz długie przebywanie na zewnątrz.",
            Zrodlo = "WHO 2021",
            Jednostka = "µg/m³"
        };
    }

    // Europejski indeks jakości powietrza
    public static Prog? OcenAqi(double? wartosc)
    {
        if (wartosc == null) return null;

        if (wartosc <= 40)
            return new Prog
            {
                WartoscGraniczna = 40,
                Poziom = "Dobry",
                Rada = "Jakość powietrza jest dobra. Możesz normalnie wychodzić.",
                Zrodlo = "EEA – European AQI",
                Jednostka = "AQI"
            };

        if (wartosc <= 60)
            return new Prog
            {
                WartoscGraniczna = 60,
                Poziom = "Umiarkowany",
                Rada = "Osoby wrażliwe powinny ograniczyć intensywny wysiłek.",
                Zrodlo = "EEA – European AQI",
                Jednostka = "AQI"
            };

        return new Prog
        {
            WartoscGraniczna = null,
            Poziom = "Zły",
            Rada = "Ogranicz intensywny wysiłek na zewnątrz.",
            Zrodlo = "EEA – European AQI",
            Jednostka = "AQI"
        };
    }

    // Indeks UV – WHO
    public static Prog? OcenUv(double? wartosc)
    {
        if (wartosc == null) return null;

        if (wartosc <= 2)
            return new Prog
            {
                WartoscGraniczna = 2,
                Poziom = "Dobry",
                Rada = "Zwykła aktywność na zewnątrz jest bezpieczna.",
                Zrodlo = "WHO – UV Index",
                Jednostka = "UV"
            };

        if (wartosc < 8)
            return new Prog
            {
                WartoscGraniczna = 7,
                Poziom = "Umiarkowany",
                Rada = "Stosuj krem z filtrem i szukaj cienia w południe.",
                Zrodlo = "WHO – UV Index",
                Jednostka = "UV"
            };

        return new Prog
        {
            WartoscGraniczna = null,
            Poziom = "Zły",
            Rada = "Unikaj długiego przebywania na słońcu.",
            Zrodlo = "WHO – UV Index",
            Jednostka = "UV"
        };
    }
}
