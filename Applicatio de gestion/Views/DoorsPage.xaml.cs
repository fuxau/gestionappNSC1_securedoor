using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion.Views;

public partial class DoorsPage : ContentPage
{
    public DoorsPage(DoorsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
