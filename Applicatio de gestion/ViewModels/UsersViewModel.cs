using System.Collections.ObjectModel;
using System.Windows.Input;
using Applicatio_de_gestion.Models;
using Applicatio_de_gestion.Models.DTOs;
using Applicatio_de_gestion.Services;
using Applicatio_de_gestion.RFID;

namespace Applicatio_de_gestion.ViewModels
{
    public class UsersViewModel : BaseViewModel
    {
        private ObservableCollection<User> _allUsers;
        private readonly PersonneService _personneService;
        private System.Timers.Timer? _refreshTimer;
        private LecteurRfid? _lecteurRfid;
        
        public UsersViewModel(PersonneService personneService)
        {
            _personneService = personneService;
            Title = "Gestion des Utilisateurs";
            _allUsers = new ObservableCollection<User>();
            Users = new ObservableCollection<User>();
            
            // Initialiser le lecteur RFID
            _lecteurRfid = new LecteurRfid
            {
                Port = 5,      // Port COM par défaut
                Baud = 19200   // Vitesse par défaut
            };
            
            AddUserCommand = new Command(async () => await AddUser());
            DeleteUserCommand = new Command<User>(async (user) => await DeleteUser(user));
            EditUserCommand = new Command<User>(async (user) => await EditUser(user));
            ShowAddUserModalCommand = new Command(() => IsAddUserModalVisible = true);
            CloseAddUserModalCommand = new Command(() => CloseAddUserModal());
            ReadNFCCommand = new Command(async () => await ReadNFC());
            AssignCardCommand = new Command<User>(async (user) => await AssignCard(user));
            RefreshCommand = new Command(async () => await LoadUsersFromApi(true));
            CloseEditUserModalCommand = new Command(() => CloseEditUserModal());
            SaveEditUserCommand = new Command(async () => await SaveEditUser());
            ReadNFCForEditCommand = new Command(async () => await ReadNFCForEdit());
            
            // Chargement initial depuis l'API
            _ = LoadUsersFromApi();
            
            // Configuration du rafraîchissement automatique toutes les 30 secondes
            SetupAutoRefresh();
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

        private bool _isConnectedToApi = false;
        public bool IsConnectedToApi
        {
            get => _isConnectedToApi;
            set => SetProperty(ref _isConnectedToApi, value);
        }

        private string _connectionStatus = "Déconnecté";
        public string ConnectionStatus
        {
            get => _connectionStatus;
            set => SetProperty(ref _connectionStatus, value);
        }

        private string _newUserEmail = string.Empty;
        public string NewUserEmail
        {
            get => _newUserEmail;
            set => SetProperty(ref _newUserEmail, value);
        }

        private string _newUserTelephone = string.Empty;
        public string NewUserTelephone
        {
            get => _newUserTelephone;
            set => SetProperty(ref _newUserTelephone, value);
        }

        private bool _isEditUserModalVisible = false;
        public bool IsEditUserModalVisible
        {
            get => _isEditUserModalVisible;
            set => SetProperty(ref _isEditUserModalVisible, value);
        }

        private string _editUserNom = string.Empty;
        public string EditUserNom
        {
            get => _editUserNom;
            set => SetProperty(ref _editUserNom, value);
        }

        private string _editUserPrenom = string.Empty;
        public string EditUserPrenom
        {
            get => _editUserPrenom;
            set => SetProperty(ref _editUserPrenom, value);
        }

        private string _editUserAcces = string.Empty;
        public string EditUserAcces
        {
            get => _editUserAcces;
            set => SetProperty(ref _editUserAcces, value);
        }

        private string _editUserEmail = string.Empty;
        public string EditUserEmail
        {
            get => _editUserEmail;
            set => SetProperty(ref _editUserEmail, value);
        }

        private string _editUserTelephone = string.Empty;
        public string EditUserTelephone
        {
            get => _editUserTelephone;
            set => SetProperty(ref _editUserTelephone, value);
        }

        private string _editUserCardUid = string.Empty;
        public string EditUserCardUid
        {
            get => _editUserCardUid;
            set => SetProperty(ref _editUserCardUid, value);
        }

        private int _editUserId = 0;
        public int EditUserId
        {
            get => _editUserId;
            set => SetProperty(ref _editUserId, value);
        }

        private bool _isReadingForEdit = false;
        public bool IsReadingForEdit
        {
            get => _isReadingForEdit;
            set => SetProperty(ref _isReadingForEdit, value);
        }

        private string _statusMessageForEdit = "Prêt à lire une carte";
        public string StatusMessageForEdit
        {
            get => _statusMessageForEdit;
            set => SetProperty(ref _statusMessageForEdit, value);
        }

        public ICommand AddUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand ShowAddUserModalCommand { get; }
        public ICommand CloseAddUserModalCommand { get; }
        public ICommand ReadNFCCommand { get; }
        public ICommand AssignCardCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand CloseEditUserModalCommand { get; }
        public ICommand SaveEditUserCommand { get; }
        public ICommand ReadNFCForEditCommand { get; }

        /// <summary>
        /// Configure le rafraîchissement automatique toutes les 30 secondes
        /// </summary>
        private void SetupAutoRefresh()
        {
            _refreshTimer = new System.Timers.Timer(30000); // 30 secondes
            _refreshTimer.Elapsed += async (sender, e) => await LoadUsersFromApi();
            _refreshTimer.AutoReset = true;
            _refreshTimer.Start();
        }

        /// <summary>
        /// Charge les utilisateurs depuis l'API
        /// </summary>
        /// <param name="showSuccessToast">Affiche un toast de succès si true</param>
        private async Task LoadUsersFromApi(bool showSuccessToast = false)
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                ConnectionStatus = "Connexion en cours...";
                
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Début chargement depuis API...");

                var response = await _personneService.GetAllPersonnesAsync();
                
                System.Diagnostics.Debug.WriteLine($"[UsersViewModel] Réponse reçue - Success: {response.Success}");

                if (response.Success && response.Data != null)
                {
                    _allUsers.Clear();
                    foreach (var user in response.Data)
                    {
                        _allUsers.Add(user);
                    }
                    FilterUsers();
                    
                    IsConnectedToApi = true;
                    ConnectionStatus = $"✅ Connecté - {_allUsers.Count} utilisateurs";
                    
                    // Notification de succès (toast) seulement si demandé
                    if (showSuccessToast)
                    {
                        await ShowToast("Données synchronisées avec succès", false);
                    }
                }
                else
                {
                    IsConnectedToApi = false;
                    ConnectionStatus = $"❌ Erreur: {response.ErrorMessage}";
                    await ShowToast($"Erreur: {response.ErrorMessage}", true);
                }
            }
            catch (Exception ex)
            {
                IsConnectedToApi = false;
                ConnectionStatus = $"❌ Erreur de connexion";
                await ShowToast($"Erreur de connexion: {ex.Message}", true);
            }
            finally
            {
                IsBusy = false;
            }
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
            NewUserEmail = string.Empty;
            NewUserTelephone = string.Empty;
            CardUid = string.Empty;
            StatusMessage = "Prêt à lire une carte";
        }

        /// <summary>
        /// Affiche une notification toast (simulée avec DisplayAlert pour MAUI)
        /// </summary>
        private async Task ShowToast(string message, bool isError)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (Application.Current?.MainPage != null)
                {
                    var title = isError ? "❌ Erreur" : "✅ Succès";
                    await Application.Current.MainPage.DisplayAlert(title, message, "OK");
                }
            });
        }

        private async Task ReadNFC()
        {
            IsReading = true;
            StatusMessage = "🔌 Connexion au lecteur RFID...";
            
            try
            {
                if (_lecteurRfid == null)
                {
                    _lecteurRfid = new LecteurRfid { Port = 5, Baud = 19200 };
                }

                if (!_lecteurRfid.bConnectedDevice)
                {
                    int statusConnection = _lecteurRfid.connectionRs();
                    
                    if (statusConnection != 0)
                    {
                        StatusMessage = $"❌ Erreur de connexion au lecteur (code: {statusConnection})";
                        IsReading = false;
                        
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            if (Application.Current?.MainPage != null)
                            {
                                await Application.Current.MainPage.DisplayAlert(
                                    "Erreur de connexion",
                                    $"Impossible de se connecter au lecteur RFID.\n\nCode d'erreur: {statusConnection}\n\nVérifiez:\n- Le lecteur est branché\n- Le port COM est correct (actuellement COM{_lecteurRfid.Port})\n- MasterRD.dll est présent",
                                    "OK");
                            }
                        });
                        
                        return;
                    }
                    
                    StatusMessage = "✅ Lecteur connecté";
                    await Task.Delay(500); // Petite pause pour montrer le message
                }

                // Lecture de la carte
                StatusMessage = "📖 Approchez la carte NFC du lecteur...";
                
                var result = await _lecteurRfid.GetCardID();
                
                if (result.Success)
                {
                    CardUid = result.CardId ?? string.Empty;
                    StatusMessage = "✅ Carte NFC lue avec succès!";
                    
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        if (Application.Current?.MainPage != null)
                        {
                            await Application.Current.MainPage.DisplayAlert(
                                "✅ Carte détectée",
                                $"UID: {result.CardId}",
                                "OK");
                        }
                    });
                }
                else
                {
                    StatusMessage = $"⚠️ {result.ErrorMessage}";
                    CardUid = string.Empty;
                    
                    // N'afficher une alerte que si ce n'est pas juste "carte absente"
                    if (result.StatusCode != 20)
                    {
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            if (Application.Current?.MainPage != null)
                            {
                                await Application.Current.MainPage.DisplayAlert(
                                    "Erreur de lecture",
                                    result.ErrorMessage,
                                    "OK");
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                CardUid = string.Empty;
                
                System.Diagnostics.Debug.WriteLine($"[ReadNFC] Exception: {ex.Message}");
                
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (Application.Current?.MainPage != null)
                    {
                        await Application.Current.MainPage.DisplayAlert(
                            "Erreur",
                            $"Une erreur s'est produite:\n{ex.Message}\n\nVérifiez que MasterRD.dll est présent dans le dossier de l'application.",
                            "OK");
                    }
                });
            }
            finally
            {
                IsReading = false;
            }
        }

        private async Task AssignCard(User user)
        {
            if (user == null) return;
            
            IsReading = true;
            StatusMessage = "🔌 Connexion au lecteur RFID...";
            
            try
            {
                if (_lecteurRfid == null)
                {
                    _lecteurRfid = new LecteurRfid { Port = 5, Baud = 19200 };
                }

                if (!_lecteurRfid.bConnectedDevice)
                {
                    int statusConnection = _lecteurRfid.connectionRs();
                    
                    if (statusConnection != 0)
                    {
                        StatusMessage = $"❌ Erreur de connexion au lecteur";
                        IsReading = false;
                        
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            if (Application.Current?.MainPage != null)
                            {
                                await Application.Current.MainPage.DisplayAlert(
                                    "Erreur",
                                    "Impossible de se connecter au lecteur RFID",
                                    "OK");
                            }
                        });
                        
                        return;
                    }
                }

                // Lecture de la carte
                StatusMessage = "📖 Approchez la carte NFC du lecteur...";
                
                // Utiliser le vrai lecteur RFID
                var result = await _lecteurRfid.GetCardID();
                
                if (result.Success)
                {
                    user.UidCarte = result.CardId;
                    
                    // Rafraîchir la liste pour mettre à jour l'affichage
                    FilterUsers();
                    
                    StatusMessage = "✅ Carte assignée avec succès!";
                    
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        if (Application.Current?.MainPage != null)
                        {
                            await Application.Current.MainPage.DisplayAlert(
                                "Succès",
                                $"Carte {result.CardId} assignée à {user.Prenom} {user.Nom}",
                                "OK");
                        }
                    });
                }
                else
                {
                    StatusMessage = $"⚠️ {result.ErrorMessage}";
                    
                    if (result.StatusCode != 20)
                    {
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            if (Application.Current?.MainPage != null)
                            {
                                await Application.Current.MainPage.DisplayAlert(
                                    "Erreur",
                                    result.ErrorMessage,
                                    "OK");
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                
                System.Diagnostics.Debug.WriteLine($"[AssignCard] Exception: {ex.Message}");
                
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (Application.Current?.MainPage != null)
                    {
                        await Application.Current.MainPage.DisplayAlert(
                            "Erreur",
                            $"Une erreur s'est produite: {ex.Message}",
                            "OK");
                    }
                });
            }
            finally
            {
                IsReading = false;
            }
        }

        private async Task AddUser()
        {
            if (string.IsNullOrWhiteSpace(NewUserNom) || string.IsNullOrWhiteSpace(NewUserPrenom) || string.IsNullOrWhiteSpace(NewUserAcces))
            {
                await ShowToast("Veuillez remplir tous les champs obligatoires", true);
                return;
            }

            try
            {
                IsBusy = true;

                var createDto = new CreatePersonneDto
                {
                    Nom = NewUserNom,
                    Prenom = NewUserPrenom,
                    TypePersonne = NewUserAcces,
                    UidCarte = string.IsNullOrWhiteSpace(CardUid) ? null : CardUid,
                    Email = string.IsNullOrWhiteSpace(NewUserEmail) ? null : NewUserEmail,
                    Telephone = string.IsNullOrWhiteSpace(NewUserTelephone) ? null : NewUserTelephone
                };

                var response = await _personneService.CreatePersonneAsync(createDto);

                if (response.Success)
                {
                    await ShowToast($"✅ {NewUserPrenom} {NewUserNom} ajouté(e) avec succès", false);
                    CloseAddUserModal();
                    await LoadUsersFromApi(false);
                }
                else
                {
                    await ShowToast($"❌ Erreur: {response.ErrorMessage}", true);
                }
            }
            catch (Exception ex)
            {
                await ShowToast($"❌ Erreur: {ex.Message}", true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteUser(User user)
        {
            if (user == null) return;

            bool result = await Application.Current.MainPage.DisplayAlert("Confirmation", $"Êtes-vous sûr de vouloir supprimer {user.Prenom} {user.Nom} ?", "Oui", "Non");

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
            EditUserId = user.Id;
            EditUserNom = user.Nom;
            EditUserPrenom = user.Prenom;
            EditUserAcces = user.AccesNecessaire;
            EditUserCardUid = user.UidCarte ?? string.Empty;
            EditUserEmail = string.Empty; // L'API ne retourne pas l'email dans le User
            EditUserTelephone = string.Empty; // L'API ne retourne pas le téléphone dans le User
            
            IsEditUserModalVisible = true;
        }

        private void CloseEditUserModal()
        {
            IsEditUserModalVisible = false;
            EditUserId = 0;
            EditUserNom = string.Empty;
            EditUserPrenom = string.Empty;
            EditUserAcces = string.Empty;
            EditUserEmail = string.Empty;
            EditUserTelephone = string.Empty;
            EditUserCardUid = string.Empty;
            IsReadingForEdit = false;
            StatusMessageForEdit = "Prêt à lire une carte";
        }

        private async Task SaveEditUser()
        {
            if (string.IsNullOrWhiteSpace(EditUserNom) || string.IsNullOrWhiteSpace(EditUserPrenom) || string.IsNullOrWhiteSpace(EditUserAcces))
            {
                await ShowToast("Veuillez remplir tous les champs obligatoires", true);
                return;
            }

            try
            {
                IsBusy = true;

                var updateDto = new UpdatePersonneDto
                {
                    Nom = EditUserNom,
                    Prenom = EditUserPrenom,
                    TypePersonne = EditUserAcces,
                    UidCarte = string.IsNullOrWhiteSpace(EditUserCardUid) ? null : EditUserCardUid,
                    Email = string.IsNullOrWhiteSpace(EditUserEmail) ? null : EditUserEmail,
                    Telephone = string.IsNullOrWhiteSpace(EditUserTelephone) ? null : EditUserTelephone
                };

                var response = await _personneService.UpdatePersonneAsync(EditUserId, updateDto);

                if (response.Success)
                {
                    await ShowToast($"✅ {EditUserPrenom} {EditUserNom} modifié(e) avec succès", false);
                    CloseEditUserModal();
                    await LoadUsersFromApi(false);
                }
                else
                {
                    await ShowToast($"❌ Erreur: {response.ErrorMessage}", true);
                }
            }
            catch (Exception ex)
            {
                await ShowToast($"❌ Erreur: {ex.Message}", true);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ReadNFCForEdit()
        {
            IsReadingForEdit = true;
            StatusMessageForEdit = "🔌 Connexion au lecteur RFID...";
            
            try
            {
                if (_lecteurRfid == null)
                {
                    _lecteurRfid = new LecteurRfid { Port = 5, Baud = 19200 };
                }

                if (!_lecteurRfid.bConnectedDevice)
                {
                    int statusConnection = _lecteurRfid.connectionRs();
                    
                    if (statusConnection != 0)
                    {
                        StatusMessageForEdit = $"❌ Erreur de connexion au lecteur (code: {statusConnection})";
                        IsReadingForEdit = false;
                        
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            if (Application.Current?.MainPage != null)
                            {
                                await Application.Current.MainPage.DisplayAlert(
                                    "Erreur de connexion",
                                    $"Impossible de se connecter au lecteur RFID.\n\nCode d'erreur: {statusConnection}\n\nVérifiez:\n- Le lecteur est branché\n- Le port COM est correct (actuellement COM{_lecteurRfid.Port})\n- MasterRD.dll est présent",
                                    "OK");
                            }
                        });
                        
                        return;
                    }
                    
                    StatusMessageForEdit = "✅ Lecteur connecté";
                    await Task.Delay(500); // Petite pause pour montrer le message
                }

                // Lecture de la carte
                StatusMessageForEdit = "📖 Approchez la carte NFC du lecteur...";
                
                var result = await _lecteurRfid.GetCardID();
                
                if (result.Success)
                {
                    EditUserCardUid = result.CardId ?? string.Empty;
                    StatusMessageForEdit = "✅ Carte NFC lue avec succès!";
                    
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        if (Application.Current?.MainPage != null)
                        {
                            await Application.Current.MainPage.DisplayAlert(
                                "✅ Carte détectée",
                                $"UID: {result.CardId}",
                                "OK");
                        }
                    });
                }
                else
                {
                    StatusMessageForEdit = $"⚠️ {result.ErrorMessage}";
                    
                    // N'afficher une alerte que si ce n'est pas juste "carte absente"
                    if (result.StatusCode != 20)
                    {
                        await MainThread.InvokeOnMainThreadAsync(async () =>
                        {
                            if (Application.Current?.MainPage != null)
                            {
                                await Application.Current.MainPage.DisplayAlert(
                                    "Erreur de lecture",
                                    result.ErrorMessage,
                                    "OK");
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                StatusMessageForEdit = $"❌ Erreur: {ex.Message}";
                
                System.Diagnostics.Debug.WriteLine($"[ReadNFCForEdit] Exception: {ex.Message}");
                
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (Application.Current?.MainPage != null)
                    {
                        await Application.Current.MainPage.DisplayAlert(
                            "Erreur",
                            $"Une erreur s'est produite:\n{ex.Message}\n\nVérifiez que MasterRD.dll est présent dans le dossier de l'application.",
                            "OK");
                    }
                });
            }
            finally
            {
                IsReadingForEdit = false;
            }
        }
    }
}
