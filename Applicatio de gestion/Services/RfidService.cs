using Applicatio_de_gestion.Interfaces;
using Applicatio_de_gestion.RFID;

namespace Applicatio_de_gestion.Services
{
    /// <summary>
    /// Service pour la communication avec le lecteur RFID SL500A-USB
    /// </summary>
    public class RfidService : IRfidService
    {
        private readonly LecteurRfid _lecteur;
        private readonly IMqttService _mqttService;
        private System.Timers.Timer? _pollingTimer;
        private bool _isPolling;

        public bool IsConnected => _lecteur.bConnectedDevice;

        public event EventHandler<RfidReadResult>? CardDetected;

        public RfidService(IMqttService mqttService)
        {
            _mqttService = mqttService;
            _lecteur = new LecteurRfid
            {
                Baud = 19200
            };
        }

        public bool Connect(int port, int baud)
        {
            _lecteur.Port = port;
            _lecteur.Baud = baud;

            int status = _lecteur.connectionRs();
            return status == 0;
        }

        public void Disconnect()
        {
            StopPolling();
            _lecteur.fermetureRs();
        }

        public async Task<RfidReadResult> ReadCardAsync()
        {
            var result = await _lecteur.GetCardID();
            
            // Publier sur MQTT si la lecture a réussi
            if (result.Success && !string.IsNullOrEmpty(result.CardId))
            {
                _ = PublishToMqttAsync(result.CardId);
            }
            
            return result;
        }

        /// <summary>
        /// Publie l'UID de la carte sur MQTT
        /// </summary>
        private async Task PublishToMqttAsync(string cardUid)
        {
            try
            {
                string payload = $"BADGE:{cardUid}";
                bool success = await _mqttService.PublishAsync("rfid/access", payload);
                
                if (success)
                {
                    System.Diagnostics.Debug.WriteLine($"[RfidService] UID publié sur MQTT: {cardUid}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[RfidService] Échec de la publication MQTT pour l'UID: {cardUid}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RfidService] Erreur lors de la publication MQTT: {ex.Message}");
            }
        }

        /// <summary>
        /// Démarre la détection automatique des cartes (polling)
        /// </summary>
        /// <param name="intervalMs">Intervalle de vérification en millisecondes (défaut: 500ms)</param>
        public void StartPolling(int intervalMs = 500)
        {
            if (_isPolling) return;

            _isPolling = true;
            _pollingTimer = new System.Timers.Timer(intervalMs);
            _pollingTimer.Elapsed += async (sender, e) => await CheckForCard();
            _pollingTimer.AutoReset = true;
            _pollingTimer.Start();
        }

        /// <summary>
        /// Arrête la détection automatique des cartes
        /// </summary>
        public void StopPolling()
        {
            _isPolling = false;
            _pollingTimer?.Stop();
            _pollingTimer?.Dispose();
            _pollingTimer = null;
        }

        private async Task CheckForCard()
        {
            if (!_isPolling || !IsConnected) return;

            try
            {
                var result = await _lecteur.GetCardID();
                
                // Ne déclencher l'événement que si une carte est détectée avec succès
                if (result.Success && !string.IsNullOrEmpty(result.CardId))
                {
                    // Publier sur MQTT
                    _ = PublishToMqttAsync(result.CardId);
                    
                    CardDetected?.Invoke(this, result);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[RfidService] Erreur lors du polling: {ex.Message}");
            }
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
