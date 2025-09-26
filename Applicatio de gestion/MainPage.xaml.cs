using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
}