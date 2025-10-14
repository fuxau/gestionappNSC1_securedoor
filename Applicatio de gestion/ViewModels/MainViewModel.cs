using System.Collections.ObjectModel;
using System.Windows.Input;
using Applicatio_de_gestion.Models;
using Applicatio_de_gestion.Services;
using Applicatio_de_gestion.Interfaces;

namespace Applicatio_de_gestion.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly PersonneService _personneService;
        private readonly IApiService _apiService;

        public MainViewModel(PersonneService personneService, IApiService apiService)
        {
            _personneService = personneService;
            _apiService = apiService;
            Title = "Tableau de Bord - Gestion NFC";
            
            NavigateToDoorsCommand = new Command(async () => await NavigateToDoors());
            NavigateToUsersCommand = new Command(async () => await NavigateToUsers());
            TestConnectionCommand = new Command(async () => await TestApiConnection());
            NavigateToMqttTestCommand = new Command(async () => await NavigateToMqttTest());
            
            InitializeData();
            
            // Test de connexion initial
            _ = TestApiConnection();
        }

        private async void InitializeData()
        {
            // Données de démonstration
            TotalUsers = 15;
            ActiveCards = 12;
            OpenDoors = 2;
            TotalDoors = 8;
            CurrentDate = DateTime.Now.ToString("dddd, dd MMMM yyyy");
            
            // Charger les vraies données depuis l'API
            await LoadApiData();
        }

        private async Task LoadApiData()
        {
            try
            {
                var response = await _personneService.GetAllPersonnesAsync();
                if (response.Success && response.Data != null)
                {
                    TotalUsers = response.Data.Count;
                    ActiveCards = response.Data.Count(u => !string.IsNullOrEmpty(u.UidCarte));
                }
            }
            catch
            {
                // En cas d'erreur, garder les données de démonstration
            }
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

        private bool _isApiConnected = false;
        public bool IsApiConnected
        {
            get => _isApiConnected;
            set => SetProperty(ref _isApiConnected, value);
        }

        private string _apiStatus = "Non testé";
        public string ApiStatus
        {
            get => _apiStatus;
            set => SetProperty(ref _apiStatus, value);
        }

        public ICommand NavigateToDoorsCommand { get; }
        public ICommand NavigateToUsersCommand { get; }
        public ICommand TestConnectionCommand { get; }
        public ICommand NavigateToMqttTestCommand { get; }

        private async Task TestApiConnection()
        {
            try
            {
                ApiStatus = "Test en cours...";
                var isConnected = await _apiService.IsConnectedAsync();
                
                if (isConnected)
                {
                    IsApiConnected = true;
                    ApiStatus = "✅ API Connectée";
                }
                else
                {
                    IsApiConnected = false;
                    ApiStatus = "❌ API Non disponible";
                }
            }
            catch
            {
                IsApiConnected = false;
                ApiStatus = "❌ Erreur de connexion";
            }
        }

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

        private async Task NavigateToMqttTest()
        {
            // Navigation vers la page de test MQTT
            await Shell.Current.GoToAsync("//mqtttest");
        }
    }
}
