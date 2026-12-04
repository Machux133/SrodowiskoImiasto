using CommunityToolkit.Mvvm.ComponentModel;

namespace ProjektHAckaton.PageModels;

public partial class PowietrzeViewModel : ObservableObject
{
    private readonly PowietrzeSerwis _serwis;

    public PowietrzeViewModel(PowietrzeSerwis serwis)
    {
        _serwis = serwis;
    }

    // » A5: IsBusy, wartości (Pm10, Pm25, Aqi, Uv) i komenda Odswiez
}
