namespace Applicatio_de_gestion.Interfaces
{
    /// <summary>
    /// Interface pour les futures intégrations NFC avec le lecteur SL500A-USB
    /// </summary>
    public interface INFCService
    {
        Task<bool> InitializeAsync();
        Task<string?> ReadCardUidAsync();
        Task<bool> WriteCardDataAsync(string uid, byte[] data);
        Task<bool> IsCardPresentAsync();
        Task<bool> DisconnectAsync();
        event EventHandler<string> CardDetected;
        event EventHandler CardRemoved;
    }
}
