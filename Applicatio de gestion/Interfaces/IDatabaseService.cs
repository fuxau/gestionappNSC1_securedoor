using Applicatio_de_gestion.Models;

namespace Applicatio_de_gestion.Interfaces
{
    /// <summary>
    /// Interface pour les futures intégrations base de données
    /// </summary>
    public interface IDatabaseService
    {
        Task<bool> InitializeAsync();
        
        // Users
        Task<List<User>> GetUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<bool> AddUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        
        // NFC Cards
        Task<List<NFCCard>> GetCardsAsync();
        Task<NFCCard?> GetCardByUidAsync(string uid);
        Task<bool> AddCardAsync(NFCCard card);
        Task<bool> UpdateCardAsync(NFCCard card);
        Task<bool> DeleteCardAsync(int id);
        
        // Doors
        Task<List<Door>> GetDoorsAsync();
        Task<Door?> GetDoorByIdAsync(int id);
        Task<bool> UpdateDoorStatusAsync(int doorId, bool isOpen);
        Task<bool> LogDoorActivityAsync(int doorId, int userId, DateTime timestamp);
    }
}
