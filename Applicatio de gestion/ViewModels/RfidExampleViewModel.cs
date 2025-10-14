using System.Windows.Input;
using Applicatio_de_gestion.Interfaces;
using Applicatio_de_gestion.RFID;

namespace Applicatio_de_gestion.ViewModels
{
    /// <summary>
    /// Exemple de ViewModel pour la gestion du lecteur RFID
    /// Ce fichier montre comment intégrer le service RFID dans l'architecture MVVM
    /// </summary>
    public class RfidExampleViewModel : BaseViewModel
    {
        private readonly IRfidService _rfidService;

        public RfidExampleViewModel(IRfidService rfidService)
        {
            _rfidService = rfidService;
            Title = "Lecteur RFID";

            // Configuration des événements
            _rfidService.CardDetected += OnCardDetected;

            // Configuration des commandes
            ConnectCommand = new Command(async () => await ConnectToReader());
            DisconnectCommand = new Command(DisconnectFromReader);
            ReadCardCommand = new Command(async () => await ReadCard());
            StartAutoDetectCommand = new Command(StartAutoDetect);
            StopAutoDetectCommand = new Command(StopAutoDetect);
        }

        #region Propriétés

        private bool _isConnected;
        public bool IsConnected
        {
            get => _isConnected;
            set => SetProperty(ref _isConnected, value);
        }

        private bool _isReading;
        public bool IsReading
        {
            get => _isReading;
            set => SetProperty(ref _isReading, value);
        }

        private bool _isAutoDetecting;
        public bool IsAutoDetecting
        {
            get => _isAutoDetecting;
            set => SetProperty(ref _isAutoDetecting, value);
        }

        private string _cardUid = string.Empty;
        public string CardUid
        {
            get => _cardUid;
            set => SetProperty(ref _cardUid, value);
        }

        private string _statusMessage = "Déconnecté";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private int _comPort = 6;
        public int ComPort
        {
            get => _comPort;
            set => SetProperty(ref _comPort, value);
        }

        private int _baudRate = 19200;
        public int BaudRate
        {
            get => _baudRate;
            set => SetProperty(ref _baudRate, value);
        }

        #endregion

        #region Commandes

        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand ReadCardCommand { get; }
        public ICommand StartAutoDetectCommand { get; }
        public ICommand StopAutoDetectCommand { get; }

        #endregion

        #region Méthodes

        private async Task ConnectToReader()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Connexion en cours...";

                bool success = _rfidService.Connect(ComPort, BaudRate);

                if (success)
                {
                    IsConnected = true;
                    StatusMessage = $"✅ Connecté sur COM{ComPort}";
                    await ShowSuccessToast("Lecteur RFID connecté");
                }
                else
                {
                    IsConnected = false;
                    StatusMessage = "❌ Échec de la connexion";
                    await ShowErrorToast("Impossible de se connecter au lecteur RFID");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                await ShowErrorToast($"Erreur de connexion: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void DisconnectFromReader()
        {
            try
            {
                if (IsAutoDetecting)
                {
                    StopAutoDetect();
                }

                _rfidService.Disconnect();
                IsConnected = false;
                StatusMessage = "Déconnecté";
                CardUid = string.Empty;
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
            }
        }

        private async Task ReadCard()
        {
            if (!IsConnected)
            {
                await ShowErrorToast("Veuillez d'abord connecter le lecteur");
                return;
            }

            if (IsReading) return;

            try
            {
                IsReading = true;
                StatusMessage = "📖 Lecture en cours...";
                CardUid = "En attente...";

                var result = await _rfidService.ReadCardAsync();

                if (result.Success)
                {
                    CardUid = result.CardId ?? "Erreur";
                    StatusMessage = "✅ Carte lue avec succès";
                    await ShowSuccessToast($"Carte détectée: {result.CardId}");
                }
                else
                {
                    CardUid = "Échec";
                    StatusMessage = $"❌ {result.ErrorMessage}";
                    await ShowErrorToast(result.ErrorMessage ?? "Erreur de lecture");
                }
            }
            catch (Exception ex)
            {
                CardUid = "Erreur";
                StatusMessage = $"❌ Erreur: {ex.Message}";
                await ShowErrorToast($"Erreur: {ex.Message}");
            }
            finally
            {
                IsReading = false;
            }
        }

        private void StartAutoDetect()
        {
            if (!IsConnected)
            {
                StatusMessage = "❌ Connectez d'abord le lecteur";
                return;
            }

            _rfidService.StartPolling(500); // Vérification toutes les 500ms
            IsAutoDetecting = true;
            StatusMessage = "🔄 Détection automatique activée";
        }

        private void StopAutoDetect()
        {
            _rfidService.StopPolling();
            IsAutoDetecting = false;
            StatusMessage = "⏸️ Détection automatique désactivée";
        }

        private void OnCardDetected(object? sender, RfidReadResult result)
        {
            // Exécuter sur le thread UI
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CardUid = result.CardId ?? "Erreur";
                StatusMessage = "✅ Carte détectée automatiquement";
            });
        }

        private async Task ShowSuccessToast(string message)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("✅ Succès", message, "OK");
                }
            });
        }

        private async Task ShowErrorToast(string message)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("❌ Erreur", message, "OK");
                }
            });
        }

        #endregion

        // Nettoyer lors de la destruction du ViewModel
        ~RfidExampleViewModel()
        {
            _rfidService.CardDetected -= OnCardDetected;
            if (IsConnected)
            {
                _rfidService.Disconnect();
            }
        }
    }
}
