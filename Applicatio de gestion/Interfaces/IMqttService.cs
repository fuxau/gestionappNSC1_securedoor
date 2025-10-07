namespace Applicatio_de_gestion.Interfaces
{
    /// <summary>
    /// Interface pour les futures intégrations MQTT
    /// </summary>
    public interface IMqttService
    {
        Task<bool> ConnectAsync(string brokerAddress, int port, string clientId);
        Task<bool> PublishAsync(string topic, string message);
        Task<bool> SubscribeAsync(string topic);
        Task<bool> UnsubscribeAsync(string topic);
        Task<bool> DisconnectAsync();
        bool IsConnected { get; }
        event EventHandler<string> MessageReceived;
        event EventHandler<bool> ConnectionStatusChanged;
    }
}
