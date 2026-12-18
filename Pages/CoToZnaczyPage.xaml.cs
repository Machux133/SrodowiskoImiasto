namespace ProjektHAckaton.Pages;

public partial class CoToZnaczyPage : ContentPage
{
    public CoToZnaczyPage(CoToZnaczyViewModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}
