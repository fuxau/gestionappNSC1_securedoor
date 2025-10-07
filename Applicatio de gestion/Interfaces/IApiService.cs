namespace Applicatio_de_gestion.Interfaces
{
    /// <summary>
    /// Interface pour les futures intégrations API
    /// </summary>
    public interface IApiService
    {
        Task<bool> AuthenticateAsync(string username, string password);
        Task<T?> GetAsync<T>(string endpoint);
        Task<bool> PostAsync<T>(string endpoint, T data);
        Task<bool> PutAsync<T>(string endpoint, T data);
        Task<bool> DeleteAsync(string endpoint);
        Task<bool> IsConnectedAsync();
    }
}
