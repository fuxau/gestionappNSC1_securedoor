using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}