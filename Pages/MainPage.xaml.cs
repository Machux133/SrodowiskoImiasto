using ProjektHAckaton.Models;
using ProjektHAckaton.PageModels;

namespace ProjektHAckaton.Pages;

public partial class MainPage : ContentPage
{
    public MainPage(MainPageModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}