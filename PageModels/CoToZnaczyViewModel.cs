using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ProjektHAckaton.Models;

namespace ProjektHAckaton.PageModels;

public record OcenaWiersza(string Nazwa, string Wartosc, string Poziom, string Prog, string Rada, string Zrodlo, Color Kolor);

public partial class CoToZnaczyViewModel : ObservableObject
{
    private readonly PowietrzeViewModel _dane;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaDane))]
    private bool _brakDanych = true;

    public bool MaDane => !BrakDanych;

    public ObservableCollection<OcenaWiersza> Oceny { get; } = new();

    public CoToZnaczyViewModel(PowietrzeViewModel dane)
    {
        _dane = dane;
        _dane.PropertyChanged += OnDaneChanged;
        Przelicz();
    }

    private void OnDaneChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(PowietrzeViewModel.IsBusy))
            Przelicz();
    }

    private void Przelicz()
    {
        Oceny.Clear();
        Dodaj("PM10", _dane.Pm10, "µg/m³", Progi.OcenPm10(_dane.Pm10));
        Dodaj("PM2.5", _dane.Pm25, "µg/m³", Progi.OcenPm25(_dane.Pm25));
        Dodaj("Europejski AQI", _dane.Aqi, "", Progi.OcenAqi(_dane.Aqi));
        Dodaj("Indeks UV", _dane.Uv, "", Progi.OcenUv(_dane.Uv));
        BrakDanych = Oceny.Count == 0;
    }

    private void Dodaj(string nazwa, double? wartosc, string jednostka, Prog? prog)
    {
        if (wartosc is null || prog is null) return;

        string progTekst = prog.WartoscGraniczna is { } g
            ? $"Poziom „{prog.Poziom}” do {g:0.#} {prog.Jednostka}"
            : $"Powyżej progu umiarkowanego ({prog.Jednostka})";

        Color kolor = prog.Poziom switch
        {
            "Dobry" => Colors.ForestGreen,
            "Umiarkowany" => Colors.Goldenrod,
            _ => Colors.Firebrick,
        };

        Oceny.Add(new OcenaWiersza(
            nazwa,
            $"{wartosc:0.#} {jednostka}".Trim(),
            prog.Poziom, progTekst, prog.Rada, $"Źródło progu: {prog.Zrodlo}", kolor));
    }
}
