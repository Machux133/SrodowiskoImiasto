using System.Collections.ObjectModel;
using System.Globalization;
using System.Net;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjektHAckaton.Models;

namespace ProjektHAckaton.PageModels;

public record GodzinaWiersz(string Godzina, string Pm10, double Wysokosc, Color Kolor);

public partial class PowietrzeViewModel : ObservableObject
{
    private const string KluczCache = "ostatnia_odpowiedz";
    private const string KluczCacheCzas = "ostatnia_odpowiedz_czas";

    private readonly PowietrzeSerwis _serwis;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    // P4: osobna flaga dla RefreshView – nie wiążemy jej z IsBusy, bo RefreshView
    // sam ustawia IsRefreshing=true przy pociągnięciu (dwukierunkowo), a IsBusy
    // służy też przyciskowi i kółku; wspólna flaga mieszałaby oba sposoby odświeżania.
    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty] private double? _pm10;
    [ObservableProperty] private double? _pm25;
    [ObservableProperty] private int? _aqi;
    [ObservableProperty] private double? _uv;

    // P2/P3: informacja o źródle i aktualności danych
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaStatus))]
    private string _status = "";

    public bool MaStatus => Status != "";
    [ObservableProperty] private string _miejsce = "Kraków";

    // kolory i poziom wg progów (z Progi) – dla kart na stronie głównej
    [ObservableProperty] private Color _kolorPm10 = Colors.Gray;
    [ObservableProperty] private Color _kolorPm25 = Colors.Gray;
    [ObservableProperty] private Color _kolorAqi = Colors.Gray;
    [ObservableProperty] private Color _kolorUv = Colors.Gray;
    [ObservableProperty] private string _poziomAqi = "—";

    partial void OnPm10Changed(double? value) => KolorPm10 = KolorPoziomu(Progi.OcenPm10(value));
    partial void OnPm25Changed(double? value) => KolorPm25 = KolorPoziomu(Progi.OcenPm25(value));
    partial void OnUvChanged(double? value) => KolorUv = KolorPoziomu(Progi.OcenUv(value));
    partial void OnAqiChanged(int? value)
    {
        var ocena = Progi.OcenAqi(value);
        KolorAqi = KolorPoziomu(ocena);
        PoziomAqi = ocena?.Poziom ?? "—";
    }

    public static Color KolorPoziomu(Prog? prog) => prog?.Poziom switch
    {
        "Dobry" => Color.FromArgb("#2E9E5B"),
        "Umiarkowany" => Color.FromArgb("#E0A100"),
        null => Colors.Gray,
        _ => Color.FromArgb("#D0393E"),
    };

    // P5
    public ObservableCollection<GodzinaWiersz> Godziny { get; } = new();

    public PowietrzeViewModel(PowietrzeSerwis serwis)
    {
        _serwis = serwis;
    }

    private bool MoznaPobrac() => !IsBusy;

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private Task Odswiez() => PobierzAsync(pokazKolko: true);

    [RelayCommand]
    private async Task Pociagnij()
    {
        try
        {
            if (!IsBusy) await PobierzAsync(pokazKolko: false);
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    private async Task PobierzAsync(bool pokazKolko)
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            if (!PokazZCache("Brak internetu"))
                await Komunikat("Brak internetu", "Połącz się z siecią i spróbuj jeszcze raz.");
            return;
        }

        Status = "";
        if (pokazKolko) IsBusy = true;
        try
        {
            var (lat, lon) = await PobierzLokalizacjeAsync();
            var dane = await _serwis.PobierzAsync(lat, lon);
            if (dane?.Teraz is null)
            {
                await Komunikat("Nie pobrano danych", "Serwer nie zwrócił pomiaru.");
                return;
            }

            Zastosuj(dane);
            Preferences.Default.Set(KluczCache, JsonSerializer.Serialize(dane));
            Preferences.Default.Set(KluczCacheCzas, DateTime.Now.ToString("o"));
            Status = (Status.Contains("pokazuję Kraków") ? Status + " " : "") + $"Aktualne dane z {DateTime.Now:HH:mm}.";
        }
        catch (HttpRequestException ex)
        {
            string tekst = ex.StatusCode == HttpStatusCode.NotFound
                ? "Nie ma takich danych."
                : "Nie udało się połączyć z serwerem.";
            if (!PokazZCache(tekst)) await Komunikat("Nie pobrano danych", tekst);
        }
        catch (TaskCanceledException)
        {
            const string tekst = "Serwer długo nie odpowiada.";
            if (!PokazZCache(tekst)) await Komunikat("Nie pobrano danych", tekst);
        }
        catch (JsonException)
        {
            await Komunikat("Nie pobrano danych", "Serwer zwrócił dane w nieoczekiwanym formacie.");
        }
        finally
        {
            if (pokazKolko) IsBusy = false;
        }
    }

    // P2: lokalizacja; gdy brak zgody/GPS → Kraków i informacja o tym
    private async Task<(double, double)> PobierzLokalizacjeAsync()
    {
        string powod;
        try
        {
            var zgoda = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (zgoda != PermissionStatus.Granted)
                zgoda = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (zgoda == PermissionStatus.Granted)
            {
                var lok = await Geolocation.Default.GetLocationAsync(
                    new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(8)));
                if (lok is not null)
                {
                    Miejsce = $"Twoja lokalizacja ({lok.Latitude:0.00}, {lok.Longitude:0.00})";
                    return (lok.Latitude, lok.Longitude);
                }
                powod = "Nie udało się ustalić lokalizacji";
            }
            else powod = "Brak zgody na lokalizację";
        }
        catch (Exception)
        {
            powod = "Lokalizacja niedostępna";
        }

        Miejsce = "Kraków";
        Status = $"{powod} – pokazuję Kraków.";
        return (PowietrzeSerwis.KrakowLat, PowietrzeSerwis.KrakowLon);
    }

    private void Zastosuj(OdpowiedzPowietrze dane)
    {
        Pm10 = dane.Teraz?.Pm10;
        Pm25 = dane.Teraz?.Pm25;
        Aqi = dane.Teraz?.Aqi;
        Uv = dane.Teraz?.Uv;

        // P5: łączymy dwie równoległe listy (czasy, wartości) w jeden wiersz po indeksie
        Godziny.Clear();
        var h = dane.Godzinowo;
        if (h?.Czasy is null || h.Pm10 is null) return;

        var teraz = DateTime.Now.AddHours(-1);
        var punkty = new List<(DateTime Czas, double? Pm10)>();
        for (int i = 0; i < Math.Min(h.Czasy.Count, h.Pm10.Count) && punkty.Count < 12; i++)
        {
            if (!DateTime.TryParse(h.Czasy[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)) continue;
            if (t < teraz) continue;
            punkty.Add((t, h.Pm10[i]));
        }

        if (punkty.Count == 0) return;
        double max = punkty.Max(p => p.Pm10 ?? 0);

        foreach (var p in punkty)
        {
            double v = p.Pm10 ?? 0;
            double wysokosc = max > 0 ? Math.Max(4, v / max * 120) : 4;   // słupek ma min. 4, max 120
            Godziny.Add(new GodzinaWiersz(
                p.Czas.ToString("HH"),
                p.Pm10 is null ? "–" : $"{v:0}",
                wysokosc,
                KolorPoziomu(Progi.OcenPm10(p.Pm10))));
        }
    }

    // P3: ostatni zapisany wynik z datą, gdy nie ma sieci/serwera
    private bool PokazZCache(string powod)
    {
        try
        {
            string json = Preferences.Default.Get(KluczCache, "");
            if (json == "") return false;
            var dane = JsonSerializer.Deserialize<OdpowiedzPowietrze>(json);
            if (dane?.Teraz is null) return false;

            Zastosuj(dane);
            var czas = DateTime.TryParse(Preferences.Default.Get(KluczCacheCzas, ""), null,
                DateTimeStyles.RoundtripKind, out var c) ? c.ToString("dd.MM.yyyy HH:mm") : "nieznanej daty";
            Status = $"{powod}. Dane NIEAKTUALNE – zapisane {czas}.";
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static Task Komunikat(string tytul, string tekst) =>
        Shell.Current.DisplayAlert(tytul, tekst, "OK");
}
