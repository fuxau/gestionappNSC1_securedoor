using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Applicatio_de_gestion.Interfaces;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;

namespace Applicatio_de_gestion.Services
{
    /// <summary>
    /// Service pour la communication MQTT
    /// </summary>
    public class MqttService : IMqttService
    {
        private IMqttClient? _mqttClient;
        private MqttClientOptions? _mqttOptions;
        private readonly string _defaultBroker = "172.31.254.110";
        private readonly int _defaultPort = 1883;
        private readonly string _defaultClientId = "MAUIRfidApp";
        private bool _isConnected;

        public bool IsConnected => _isConnected && _mqttClient?.IsConnected == true;

        public event EventHandler<string>? MessageReceived;
        public event EventHandler<bool>? ConnectionStatusChanged;

        public MqttService()
        {
            InitializeMqttClient();
            
            // Connexion automatique au démarrage
            _ = Task.Run(async () => 
            {
                await Task.Delay(1000); // Attendre 1 seconde pour que l'application soit prête
                await ConnectAsync(_defaultBroker, _defaultPort, _defaultClientId);
            });
        }

        private void InitializeMqttClient()
        {
            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient();

            // Configuration des événements
            _mqttClient.ConnectedAsync += OnConnectedAsync;
            _mqttClient.DisconnectedAsync += OnDisconnectedAsync;
            _mqttClient.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;
        }

        public async Task<bool> ConnectAsync(string brokerAddress, int port, string clientId)
        {
            try
            {
                if (_mqttClient == null)
                {
                    InitializeMqttClient();
                }

                if (IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine("[MqttService] Déjà connecté");
                    return true;
                }

                _mqttOptions = new MqttClientOptionsBuilder()
                    .WithTcpServer(brokerAddress, port)
                    .WithClientId(clientId)
                    .WithCleanSession()
                    .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                    .Build();

                System.Diagnostics.Debug.WriteLine($"[MqttService] Connexion à {brokerAddress}:{port}...");
                
                var result = await _mqttClient!.ConnectAsync(_mqttOptions, CancellationToken.None);

                _isConnected = result.ResultCode == MqttClientConnectResultCode.Success;
                
                System.Diagnostics.Debug.WriteLine($"[MqttService] Résultat connexion: {result.ResultCode}");
                
                return _isConnected;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MqttService] Erreur connexion: {ex.Message}");
                _isConnected = false;
                return false;
            }
        }

        public async Task<bool> PublishAsync(string topic, string message)
        {
            try
            {
                if (!IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine("[MqttService] Non connecté, tentative de connexion...");
                    bool connected = await ConnectAsync(_defaultBroker, _defaultPort, _defaultClientId);
                    if (!connected)
                    {
                        System.Diagnostics.Debug.WriteLine("[MqttService] Échec de la connexion");
                        return false;
                    }
                }

                var applicationMessage = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(message)
                    .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                    .WithRetainFlag(false)
                    .Build();

                System.Diagnostics.Debug.WriteLine($"[MqttService] Publication sur {topic}: {message}");
                
                var result = await _mqttClient!.PublishAsync(applicationMessage, CancellationToken.None);

                bool success = result.ReasonCode == MqttClientPublishReasonCode.Success;
                
                System.Diagnostics.Debug.WriteLine($"[MqttService] Résultat publication: {result.ReasonCode}");
                
                return success;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MqttService] Erreur publication: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SubscribeAsync(string topic)
        {
            try
            {
                if (!IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine("[MqttService] Non connecté, impossible de s'abonner");
                    return false;
                }

                var subscribeOptions = new MqttClientSubscribeOptionsBuilder()
                    .WithTopicFilter(f => f.WithTopic(topic))
                    .Build();

                System.Diagnostics.Debug.WriteLine($"[MqttService] Abonnement au topic: {topic}");
                
                var result = await _mqttClient!.SubscribeAsync(subscribeOptions, CancellationToken.None);

                bool success = result.Items.Count > 0;
                
                System.Diagnostics.Debug.WriteLine($"[MqttService] Résultat abonnement: {success}");
                
                return success;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MqttService] Erreur abonnement: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UnsubscribeAsync(string topic)
        {
            try
            {
                if (!IsConnected)
                {
                    return false;
                }

                var unsubscribeOptions = new MqttClientUnsubscribeOptionsBuilder()
                    .WithTopicFilter(topic)
                    .Build();

                System.Diagnostics.Debug.WriteLine($"[MqttService] Désabonnement du topic: {topic}");
                
                await _mqttClient!.UnsubscribeAsync(unsubscribeOptions, CancellationToken.None);
                
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MqttService] Erreur désabonnement: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DisconnectAsync()
        {
            try
            {
                if (_mqttClient != null && IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine("[MqttService] Déconnexion...");
                    
                    await _mqttClient.DisconnectAsync();
                    _isConnected = false;
                    
                    System.Diagnostics.Debug.WriteLine("[MqttService] Déconnecté");
                    return true;
                }
                
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MqttService] Erreur déconnexion: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Publie l'UID d'une carte RFID sur le topic rfid/access
        /// </summary>
        public async Task<bool> PublishRfidAccessAsync(string cardUid)
        {
            string payload = $"BADGE:{cardUid}";
            return await PublishAsync("rfid/access", payload);
        }

        private Task OnConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            _isConnected = true;
            System.Diagnostics.Debug.WriteLine("[MqttService] Événement: Connecté au broker");
            ConnectionStatusChanged?.Invoke(this, true);
            return Task.CompletedTask;
        }

        private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            _isConnected = false;
            System.Diagnostics.Debug.WriteLine($"[MqttService] Événement: Déconnecté du broker - Raison: {arg.Reason}");
            ConnectionStatusChanged?.Invoke(this, false);
            return Task.CompletedTask;
        }

        private Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs arg)
        {
            var payload = Encoding.UTF8.GetString(arg.ApplicationMessage.PayloadSegment);
            System.Diagnostics.Debug.WriteLine($"[MqttService] Message reçu sur {arg.ApplicationMessage.Topic}: {payload}");
            MessageReceived?.Invoke(this, payload);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _ = DisconnectAsync();
            _mqttClient?.Dispose();
        }
    }
}
