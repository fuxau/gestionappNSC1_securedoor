using System.Collections.ObjectModel;
using System.Windows.Input;
using Applicatio_de_gestion.Models;

namespace Applicatio_de_gestion.ViewModels
{
    public class UsersViewModel : BaseViewModel
    {
        private ObservableCollection<User> _allUsers;
        
        public UsersViewModel()
        {
            Title = "Gestion des Utilisateurs";
            _allUsers = new ObservableCollection<User>();
            Users = new ObservableCollection<User>();
            
            AddUserCommand = new Command(async () => await AddUser());
            DeleteUserCommand = new Command<User>(async (user) => await DeleteUser(user));
            EditUserCommand = new Command<User>(async (user) => await EditUser(user));
            ShowAddUserModalCommand = new Command(() => IsAddUserModalVisible = true);
            CloseAddUserModalCommand = new Command(() => CloseAddUserModal());
            ReadNFCCommand = new Command(async () => await ReadNFC());
            AssignCardCommand = new Command<User>(async (user) => await AssignCard(user));
            
            LoadUsers();
        }

        public ObservableCollection<User> Users { get; }

        private string _newUserNom = string.Empty;
        public string NewUserNom
        {
            get => _newUserNom;
            set => SetProperty(ref _newUserNom, value);
        }

        private string _newUserPrenom = string.Empty;
        public string NewUserPrenom
        {
            get => _newUserPrenom;
            set => SetProperty(ref _newUserPrenom, value);
        }

        private string _newUserAcces = string.Empty;
        public string NewUserAcces
        {
            get => _newUserAcces;
            set => SetProperty(ref _newUserAcces, value);
        }

        private User? _selectedUser;
        public User? SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterUsers();
                }
            }
        }

        private bool _isAddUserModalVisible = false;
        public bool IsAddUserModalVisible
        {
            get => _isAddUserModalVisible;
            set => SetProperty(ref _isAddUserModalVisible, value);
        }

        private bool _isReading = false;
        public bool IsReading
        {
            get => _isReading;
            set => SetProperty(ref _isReading, value);
        }

        private string _cardUid = string.Empty;
        public string CardUid
        {
            get => _cardUid;
            set => SetProperty(ref _cardUid, value);
        }

        private string _statusMessage = "Prêt à lire une carte";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand ShowAddUserModalCommand { get; }
        public ICommand CloseAddUserModalCommand { get; }
        public ICommand ReadNFCCommand { get; }
        public ICommand AssignCardCommand { get; }

        private void LoadUsers()
        {
            // Données de démonstration
            _allUsers.Add(new User 
            { 
                Id = 1, 
                Nom = "Dupont", 
                Prenom = "Jean",
                AccesNecessaire = "Niveau 1",
                UidCarte = "04:52:7A:B2:3C:80"
            });
            
            _allUsers.Add(new User 
            { 
                Id = 2, 
                Nom = "Martin", 
                Prenom = "Marie",
                AccesNecessaire = "Niveau 2",
                UidCarte = "04:A3:2B:C1:5D:90"
            });
            
            _allUsers.Add(new User 
            { 
                Id = 3, 
                Nom = "Durand", 
                Prenom = "Pierre",
                AccesNecessaire = "Niveau 3",
                UidCarte = null
            });
            
            FilterUsers();
        }

        private void FilterUsers()
        {
            Users.Clear();
            
            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _allUsers
                : _allUsers.Where(u => 
                    u.Nom.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    u.Prenom.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (u.UidCarte != null && u.UidCarte.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
            
            foreach (var user in filtered)
            {
                Users.Add(user);
            }
        }

        private void CloseAddUserModal()
        {
            IsAddUserModalVisible = false;
            NewUserNom = string.Empty;
            NewUserPrenom = string.Empty;
            NewUserAcces = string.Empty;
            CardUid = string.Empty;
            StatusMessage = "Prêt à lire une carte";
        }

        private async Task ReadNFC()
        {
            IsReading = true;
            StatusMessage = "📖 Approchez la carte NFC du lecteur...";
            
            // Simulation de lecture NFC
            await Task.Delay(2000);
            
            // Génération d'un UID simulé
            var random = new Random();
            CardUid = $"04:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}";
            StatusMessage = "✅ Carte NFC lue avec succès!";
            IsReading = false;
        }

        private async Task AssignCard(User user)
        {
            if (user == null) return;
            
            StatusMessage = "📖 Approchez la carte NFC du lecteur...";
            
            // Simulation de lecture NFC
            await Task.Delay(2000);
            
            // Génération d'un UID simulé et assignation
            var random = new Random();
            var newUid = $"04:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}:{random.Next(10, 99):X2}";
            user.UidCarte = newUid;
            
            // Rafraîchir la liste pour mettre à jour l'affichage
            FilterUsers();
            
            await Application.Current.MainPage.DisplayAlert("Succès", $"Carte {newUid} assignée à {user.Prenom} {user.Nom}", "OK");
            StatusMessage = "✅ Carte assignée avec succès!";
        }

        private async Task AddUser()
        {
            if (string.IsNullOrWhiteSpace(NewUserNom) || 
                string.IsNullOrWhiteSpace(NewUserPrenom) || 
                string.IsNullOrWhiteSpace(NewUserAcces))
            {
                await Application.Current.MainPage.DisplayAlert("Erreur", "Veuillez remplir tous les champs", "OK");
                return;
            }

            var newUser = new User
            {
                Id = _allUsers.Count + 1,
                Nom = NewUserNom,
                Prenom = NewUserPrenom,
                AccesNecessaire = NewUserAcces,
                UidCarte = string.IsNullOrWhiteSpace(CardUid) ? null : CardUid
            };

            _allUsers.Add(newUser);
            FilterUsers();
            
            CloseAddUserModal();

            await Application.Current.MainPage.DisplayAlert("Succès", "Utilisateur ajouté avec succès", "OK");
        }

        private async Task DeleteUser(User user)
        {
            if (user == null) return;

            bool result = await Application.Current.MainPage.DisplayAlert(
                "Confirmation", 
                $"Êtes-vous sûr de vouloir supprimer {user.Prenom} {user.Nom} ?", 
                "Oui", "Non");

            if (result)
            {
                _allUsers.Remove(user);
                FilterUsers();
            }
        }

        private async Task EditUser(User user)
        {
            if (user == null) return;
            
            SelectedUser = user;
            // Dans une vraie application, ceci ouvrirait une page d'édition
            await Application.Current.MainPage.DisplayAlert("Info", $"Édition de {user.Prenom} {user.Nom}", "OK");
        }
    }
}
