using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Networking;
using System.Net;
using System.Text.Json;


namespace ProjektHAckaton.PageModels;

public partial class PowietrzeViewModel : ObservableObject
{
    private readonly PowietrzeSerwis _serwis;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private double? _pm10;

    [ObservableProperty]
    private double? _pm25;

    [ObservableProperty]
    private int? _aqi;

    [ObservableProperty]
    private double? _uv;

    public PowietrzeViewModel(PowietrzeSerwis serwis)
    {
        _serwis = serwis;
    }

    private bool MoznaPobrac() => !IsBusy;

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await Shell.Current.DisplayAlert(
                "Brak internetu",
                "Połącz się z siecią i spróbuj jeszcze raz.",
                "OK");
            return;
        }

        IsBusy = true;
        try
        {
            var dane = await _serwis.PobierzAsync();

            Pm10 = dane?.Teraz?.Pm10;
            Pm25 = dane?.Teraz?.Pm25;
            Aqi = dane?.Teraz?.Aqi;
            Uv = dane?.Teraz?.Uv;
        }
        catch (HttpRequestException ex) 
        {
            string tekst = ex.StatusCode == HttpStatusCode.NotFound
                ? "Nie ma takich danych."
                : "Nie udało się połączyć z serwerem.";
            await Shell.Current.DisplayAlert("Nie pobrano danych", tekst, "OK");
        }
        catch (TaskCanceledException) 
        {
            await Shell.Current.DisplayAlert("Nie pobrano danych", "Serwer długo nie odpowiada.", "OK");
        }
        catch (JsonException)
        {
            await Shell.Current.DisplayAlert("Nie pobrano danych", "Serwer zwrócił dane w nieoczekiwanym formacie.", "OK");
        }
        finally
        {
            IsBusy = false; 
        }
    }
}

