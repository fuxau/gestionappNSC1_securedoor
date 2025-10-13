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
        private System.Timers.Timer? _pollingTimer;
        private bool _isPolling;

        public bool IsConnected => _lecteur.bConnectedDevice;

        public event EventHandler<RfidReadResult>? CardDetected;

        public RfidService()
        {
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
            return await _lecteur.GetCardID();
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
