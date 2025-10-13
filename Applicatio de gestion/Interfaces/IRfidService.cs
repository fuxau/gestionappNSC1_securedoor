using Applicatio_de_gestion.RFID;

namespace Applicatio_de_gestion.Interfaces
{
    /// <summary>
    /// Interface pour le service RFID (lecteur SL500A-USB)
    /// </summary>
    public interface IRfidService
    {
        /// <summary>
        /// Connecte le lecteur RFID
        /// </summary>
        /// <param name="port">Numéro du port COM (ex: 1 pour COM1)</param>
        /// <param name="baud">Vitesse de communication (généralement 19200)</param>
        /// <returns>true si la connexion a réussi</returns>
        bool Connect(int port, int baud);

        /// <summary>
        /// Déconnecte le lecteur RFID
        /// </summary>
        void Disconnect();

        /// <summary>
        /// Lit l'identifiant d'une carte RFID
        /// </summary>
        /// <returns>Résultat de la lecture avec succès/erreur</returns>
        Task<RfidReadResult> ReadCardAsync();

        /// <summary>
        /// Indique si le lecteur est actuellement connecté
        /// </summary>
        bool IsConnected { get; }

        /// <summary>
        /// Démarre la détection automatique des cartes (polling)
        /// </summary>
        /// <param name="intervalMs">Intervalle de vérification en millisecondes (défaut: 500ms)</param>
        void StartPolling(int intervalMs = 500);

        /// <summary>
        /// Arrête la détection automatique des cartes
        /// </summary>
        void StopPolling();

        /// <summary>
        /// Événement déclenché lorsqu'une carte est détectée
        /// </summary>
        event EventHandler<RfidReadResult>? CardDetected;
    }
}
