namespace ProjektHAckaton.Pages;

public partial class MainPage : ContentPage
{
    public MainPage(PowietrzeViewModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}
