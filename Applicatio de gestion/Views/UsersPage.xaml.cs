using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion.Views;

public partial class UsersPage : ContentPage
{
    public UsersPage(UsersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
