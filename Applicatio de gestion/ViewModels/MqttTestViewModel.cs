using System;
using System.Windows.Input;
using Applicatio_de_gestion.Interfaces;

namespace Applicatio_de_gestion.ViewModels
{
    /// <summary>
    /// ViewModel pour tester la connexion MQTT
    /// </summary>
    public class MqttTestViewModel : BaseViewModel
    {
        private readonly IMqttService _mqttService;

        public MqttTestViewModel(IMqttService mqttService)
        {
            _mqttService = mqttService;
            Title = "Test MQTT";

            // Configuration des événements
            _mqttService.ConnectionStatusChanged += OnConnectionStatusChanged;
            _mqttService.MessageReceived += OnMessageReceived;

            // Configuration des commandes
            ConnectCommand = new Command(async () => await ConnectToMqtt());
            DisconnectCommand = new Command(async () => await DisconnectFromMqtt());
            PublishTestCommand = new Command(async () => await PublishTest());
            PublishRfidCommand = new Command(async () => await PublishRfid());
        }

        #region Propriétés

        private bool _isConnected;
        public bool IsConnected
        {
            get => _isConnected;
            set => SetProperty(ref _isConnected, value);
        }

        private string _brokerAddress = "172.31.254.110";
        public string BrokerAddress
        {
            get => _brokerAddress;
            set => SetProperty(ref _brokerAddress, value);
        }

        private int _brokerPort = 1883;
        public int BrokerPort
        {
            get => _brokerPort;
            set => SetProperty(ref _brokerPort, value);
        }

        private string _clientId = "MAUITestClient";
        public string ClientId
        {
            get => _clientId;
            set => SetProperty(ref _clientId, value);
        }

        private string _topic = "rfid/access";
        public string Topic
        {
            get => _topic;
            set => SetProperty(ref _topic, value);
        }

        private string _message = "BADGE:TEST123456";
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        private string _statusMessage = "Déconnecté";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private string _logs = string.Empty;
        public string Logs
        {
            get => _logs;
            set => SetProperty(ref _logs, value);
        }

        #endregion

        #region Commandes

        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand PublishTestCommand { get; }
        public ICommand PublishRfidCommand { get; }

        #endregion

        #region Méthodes

        private async Task ConnectToMqtt()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Connexion en cours...";
                AddLog($"Tentative de connexion à {BrokerAddress}:{BrokerPort}...");

                bool success = await _mqttService.ConnectAsync(BrokerAddress, BrokerPort, ClientId);

                if (success)
                {
                    IsConnected = true;
                    StatusMessage = $"✅ Connecté à {BrokerAddress}:{BrokerPort}";
                    AddLog($"✅ Connexion réussie!");
                    await ShowAlert("Succès", "Connecté au broker MQTT");
                }
                else
                {
                    IsConnected = false;
                    StatusMessage = "❌ Échec de la connexion";
                    AddLog("❌ Échec de la connexion");
                    await ShowAlert("Erreur", "Impossible de se connecter au broker MQTT");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                AddLog($"❌ Exception: {ex.Message}");
                AddLog($"   Stack: {ex.StackTrace}");
                await ShowAlert("Erreur", $"Exception: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DisconnectFromMqtt()
        {
            try
            {
                StatusMessage = "Déconnexion en cours...";
                AddLog("Déconnexion...");

                await _mqttService.DisconnectAsync();
                IsConnected = false;
                StatusMessage = "Déconnecté";
                AddLog("✅ Déconnecté");
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                AddLog($"❌ Erreur déconnexion: {ex.Message}");
            }
        }

        private async Task PublishTest()
        {
            if (!IsConnected)
            {
                await ShowAlert("Erreur", "Veuillez d'abord vous connecter");
                return;
            }

            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Publication en cours...";
                AddLog($"Publication sur '{Topic}': {Message}");

                bool success = await _mqttService.PublishAsync(Topic, Message);

                if (success)
                {
                    StatusMessage = "✅ Message publié";
                    AddLog("✅ Message publié avec succès");
                    await ShowAlert("Succès", "Message publié sur MQTT");
                }
                else
                {
                    StatusMessage = "❌ Échec de la publication";
                    AddLog("❌ Échec de la publication");
                    await ShowAlert("Erreur", "Échec de la publication du message");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                AddLog($"❌ Exception: {ex.Message}");
                await ShowAlert("Erreur", $"Exception: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task PublishRfid()
        {
            if (!IsConnected)
            {
                await ShowAlert("Erreur", "Veuillez d'abord vous connecter");
                return;
            }

            if (IsBusy) return;

            try
            {
                IsBusy = true;
                StatusMessage = "Publication RFID en cours...";
                
                string testUid = "ABC12345";
                AddLog($"Publication RFID UID: {testUid}");

                bool success = await _mqttService.PublishAsync("rfid/access", $"BADGE:{testUid}");

                if (success)
                {
                    StatusMessage = "✅ RFID publié";
                    AddLog("✅ UID RFID publié avec succès");
                    await ShowAlert("Succès", $"UID {testUid} publié sur rfid/access");
                }
                else
                {
                    StatusMessage = "❌ Échec de la publication";
                    AddLog("❌ Échec de la publication RFID");
                    await ShowAlert("Erreur", "Échec de la publication RFID");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Erreur: {ex.Message}";
                AddLog($"❌ Exception: {ex.Message}");
                await ShowAlert("Erreur", $"Exception: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OnConnectionStatusChanged(object? sender, bool isConnected)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsConnected = isConnected;
                StatusMessage = isConnected ? "✅ Connecté" : "❌ Déconnecté";
                AddLog($"Événement: Statut connexion changé - {(isConnected ? "Connecté" : "Déconnecté")}");
            });
        }

        private void OnMessageReceived(object? sender, string message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                AddLog($"Message reçu: {message}");
            });
        }

        private void AddLog(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            Logs += $"[{timestamp}] {message}\n";
        }

        private async Task ShowAlert(string title, string message)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert(title, message, "OK");
                }
            });
        }

        #endregion

        ~MqttTestViewModel()
        {
            _mqttService.ConnectionStatusChanged -= OnConnectionStatusChanged;
            _mqttService.MessageReceived -= OnMessageReceived;
        }
    }
}
