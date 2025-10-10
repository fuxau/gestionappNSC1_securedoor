using Applicatio_de_gestion.Interfaces;

namespace Applicatio_de_gestion.Services
{
    /// <summary>
    /// Service API de démonstration pour tester l'application sans connexion réelle
    /// À utiliser temporairement pendant le débogage de l'API
    /// </summary>
    public class MockApiService : IApiService
    {
        private bool _isAuthenticated = false;

        public Task<bool> AuthenticateAsync(string username, string password)
        {
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ⚠️ Mode DEMO - Authentification simulée");
            System.Diagnostics.Debug.WriteLine($"[MockAPI] Username: {username}");
            
            // Simule une authentification réussie
            _isAuthenticated = (username == "NSC1_API" && password == "Jone_Porte!87-/");
            
            if (_isAuthenticated)
            {
                System.Diagnostics.Debug.WriteLine($"[MockAPI] ✅ Authentification simulée réussie");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[MockAPI] ❌ Credentials incorrects");
            }
            
            return Task.FromResult(_isAuthenticated);
        }

        public Task<T?> GetAsync<T>(string endpoint)
        {
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ⚠️ Mode DEMO - GET {endpoint}");
            
            if (!_isAuthenticated)
            {
                throw new UnauthorizedAccessException("Non authentifié");
            }

            // Retourne null pour forcer l'utilisation des données de démonstration
            return Task.FromResult<T?>(default(T));
        }

        public Task<bool> PostAsync<T>(string endpoint, T data)
        {
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ⚠️ Mode DEMO - POST {endpoint}");
            
            if (!_isAuthenticated)
            {
                throw new UnauthorizedAccessException("Non authentifié");
            }

            // Simule un succès
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ✅ POST simulé avec succès");
            return Task.FromResult(true);
        }

        public Task<bool> PutAsync<T>(string endpoint, T data)
        {
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ⚠️ Mode DEMO - PUT {endpoint}");
            
            if (!_isAuthenticated)
            {
                throw new UnauthorizedAccessException("Non authentifié");
            }

            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(string endpoint)
        {
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ⚠️ Mode DEMO - DELETE {endpoint}");
            
            if (!_isAuthenticated)
            {
                throw new UnauthorizedAccessException("Non authentifié");
            }

            return Task.FromResult(true);
        }

        public Task<bool> IsConnectedAsync()
        {
            System.Diagnostics.Debug.WriteLine($"[MockAPI] ⚠️ Mode DEMO - Test de connexion");
            // Simule une connexion réussie
            return Task.FromResult(true);
        }
    }
}
