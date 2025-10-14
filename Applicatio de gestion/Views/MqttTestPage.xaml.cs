using Applicatio_de_gestion.ViewModels;

namespace Applicatio_de_gestion.Views;

public partial class MqttTestPage : ContentPage
{
    public MqttTestPage(MqttTestViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
