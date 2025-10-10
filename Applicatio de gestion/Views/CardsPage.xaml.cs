using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion.Views;

public partial class CardsPage : ContentPage
{
    public CardsPage(CardsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
