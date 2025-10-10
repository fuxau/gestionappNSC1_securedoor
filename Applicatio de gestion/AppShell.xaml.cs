namespace Applicatio_de_gestion;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        // Enregistrement des routes pour la navigation
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute(nameof(Views.UsersPage), typeof(Views.UsersPage));
        Routing.RegisterRoute(nameof(Views.DoorsPage), typeof(Views.DoorsPage));
        Routing.RegisterRoute(nameof(Views.CardsPage), typeof(Views.CardsPage));
    }
}