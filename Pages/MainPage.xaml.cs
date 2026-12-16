namespace ProjektHAckaton.Pages;

public partial class MainPage : ContentPage
{
    private readonly PowietrzeViewModel _model;
    private bool _zainicjowano;

    public MainPage(PowietrzeViewModel model)
    {
        InitializeComponent();
        BindingContext = _model = model;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_zainicjowano) return;
        _zainicjowano = true;
        await _model.OdswiezCommand.ExecuteAsync(null);
    }
}
