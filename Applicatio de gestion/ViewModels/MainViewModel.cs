using System.Collections.ObjectModel;
using System.Windows.Input;
using Applicatio_de_gestion.Models;

namespace Applicatio_de_gestion.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MainViewModel()
        {
            Title = "Tableau de Bord - Gestion NFC";
            InitializeData();
            
            NavigateToDoorsCommand = new Command(async () => await NavigateToDoors());
            NavigateToUsersCommand = new Command(async () => await NavigateToUsers());
        }

        private void InitializeData()
        {
            // Données de démonstration
            TotalUsers = 15;
            ActiveCards = 12;
            OpenDoors = 2;
            TotalDoors = 8;
            CurrentDate = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        private int _totalUsers;
        public int TotalUsers
        {
            get => _totalUsers;
            set => SetProperty(ref _totalUsers, value);
        }

        private int _activeCards;
        public int ActiveCards
        {
            get => _activeCards;
            set => SetProperty(ref _activeCards, value);
        }

        private int _openDoors;
        public int OpenDoors
        {
            get => _openDoors;
            set => SetProperty(ref _openDoors, value);
        }

        private int _totalDoors;
        public int TotalDoors
        {
            get => _totalDoors;
            set => SetProperty(ref _totalDoors, value);
        }

        private string _currentDate = string.Empty;
        public string CurrentDate
        {
            get => _currentDate;
            set => SetProperty(ref _currentDate, value);
        }

        public ICommand NavigateToDoorsCommand { get; }
        public ICommand NavigateToUsersCommand { get; }

        private async Task NavigateToDoors()
        {
            // Navigation vers la page d'état des portes
            await Shell.Current.GoToAsync("//doors");
        }

        private async Task NavigateToUsers()
        {
            // Navigation vers la page de gestion des utilisateurs
            await Shell.Current.GoToAsync("//users");
        }
    }
}
