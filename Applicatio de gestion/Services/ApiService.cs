using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Applicatio_de_gestion.Interfaces;
using Applicatio_de_gestion.Models;
using Applicatio_de_gestion.Models.DTOs;

namespace Applicatio_de_gestion.Services
{
    /// <summary>
    /// Service d'intégration avec l'API NSC1
    /// Gère l'authentification JWT et les requêtes HTTP
    /// </summary>
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private string? _jwtToken;
        private DateTime _tokenExpiration;
        private const string BaseUrl = "https://kasalali.alwaysdata.net/API_NSC1/";
        private const string Username = "NSC1_API";
        private const string Password = "Jone_Porte!87-/";
        private const int TokenValiditySeconds = 3600;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            
            // Forcer TLS 1.2 pour la compatibilité avec l'API
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            
            LogService.Log($"[API] Initialisation - BaseUrl: {BaseUrl}");
            LogService.Log($"[API] SecurityProtocol: {System.Net.ServicePointManager.SecurityProtocol}");
            
            // Charger le token depuis le cache
            LoadTokenFromCache();
        }
        
        /// <summary>
        /// Charge le token JWT depuis le cache (Preferences)
        /// </summary>
        private void LoadTokenFromCache()
        {
            try
            {
                var cachedToken = Preferences.Get("jwt_token", string.Empty);
                var expirationString = Preferences.Get("jwt_expiration", string.Empty);
                
                if (!string.IsNullOrEmpty(cachedToken) && !string.IsNullOrEmpty(expirationString))
                {
                    if (DateTime.TryParse(expirationString, out var expiration))
                    {
                        if (DateTime.Now < expiration.AddMinutes(-5))
                        {
                            _jwtToken = cachedToken;
                            _tokenExpiration = expiration;
                            _httpClient.DefaultRequestHeaders.Authorization = 
                                new AuthenticationHeaderValue("Bearer", _jwtToken);
                            LogService.Log($"[API] ✅ Token chargé depuis le cache, valide jusqu'à {_tokenExpiration}");
                        }
                        else
                        {
                            LogService.Log($"[API] Token en cache expiré, suppression...");
                            ClearTokenCache();
                        }
                    }
                }
                else
                {
                    LogService.Log($"[API] Aucun token en cache");
                }
            }
            catch (Exception ex)
            {
                LogService.Log($"[API] ❌ Erreur chargement cache: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Sauvegarde le token JWT dans le cache
        /// </summary>
        private void SaveTokenToCache()
        {
            try
            {
                Preferences.Set("jwt_token", _jwtToken);
                Preferences.Set("jwt_expiration", _tokenExpiration.ToString("O"));
                LogService.Log($"[API] ✅ Token sauvegardé en cache");
            }
            catch (Exception ex)
            {
                LogService.Log($"[API] ❌ Erreur sauvegarde cache: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Supprime le token du cache
        /// </summary>
        private void ClearTokenCache()
        {
            try
            {
                Preferences.Remove("jwt_token");
                Preferences.Remove("jwt_expiration");
            }
            catch { }
        }

        /// <summary>
        /// Authentifie l'utilisateur et récupère un token JWT
        /// </summary>
        public async Task<bool> AuthenticateAsync(string username, string password)
        {
            try
            {
                LogService.Log($"[API] Tentative d'authentification pour {username}...");
                
                var loginData = new
                {
                    username = username,
                    password = password
                };

                LogService.Log($"[API] URL: {_httpClient.BaseAddress}login");
                
                var response = await _httpClient.PostAsJsonAsync("login", loginData);
                
                LogService.Log($"[API] Status Code: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    LogService.Log($"[API] Réponse: {content.Substring(0, Math.Min(100, content.Length))}...");
                    
                    // Désérialiser depuis le contenu déjà lu
                    var tokenResponse = JsonSerializer.Deserialize<JwtTokenResponse>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    if (tokenResponse != null && !string.IsNullOrEmpty(tokenResponse.Token))
                    {
                        _jwtToken = tokenResponse.Token;
                        _tokenExpiration = DateTime.Now.AddSeconds(TokenValiditySeconds);
                        _httpClient.DefaultRequestHeaders.Authorization = 
                            new AuthenticationHeaderValue("Bearer", _jwtToken);
                        
                        // Sauvegarder en cache
                        SaveTokenToCache();
                        
                        LogService.Log($"[API] ✅ Authentification réussie! Token reçu et sauvegardé.");
                        return true;
                    }
                    else
                    {
                        LogService.Log($"[API] ❌ Token vide ou null dans la réponse");
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    LogService.Log($"[API] ❌ Erreur {response.StatusCode}: {errorContent}");
                }

                return false;
            }
            catch (Exception ex)
            {
                LogService.Log($"[API] ❌ Exception d'authentification: {ex.GetType().Name}");
                LogService.Log($"[API] Message: {ex.Message}");
                
                if (ex.InnerException != null)
                {
                    LogService.Log($"[API] InnerException: {ex.InnerException.GetType().Name}");
                    LogService.Log($"[API] InnerMessage: {ex.InnerException.Message}");
                }
                
                return false;
            }
        }

        /// <summary>
        /// Vérifie si le token est toujours valide et le renouvelle si nécessaire
        /// </summary>
        private async Task<bool> EnsureAuthenticatedAsync()
        {
            if (string.IsNullOrEmpty(_jwtToken) || DateTime.Now >= _tokenExpiration.AddMinutes(-5))
            {
                LogService.Log($"[API] Token absent ou expiré, authentification nécessaire...");
                var result = await AuthenticateAsync(Username, Password);
                LogService.Log($"[API] Résultat authentification: {result}");
                return result;
            }
            LogService.Log($"[API] Token valide jusqu'à {_tokenExpiration}");
            return true;
        }

        /// <summary>
        /// Effectue une requête GET générique
        /// </summary>
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                if (!await EnsureAuthenticatedAsync())
                {
                    throw new UnauthorizedAccessException("Impossible de s'authentifier à l'API");
                }

                var response = await _httpClient.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GET {endpoint}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Effectue une requête POST générique
        /// </summary>
        public async Task<bool> PostAsync<T>(string endpoint, T data)
        {
            try
            {
                if (!await EnsureAuthenticatedAsync())
                {
                    throw new UnauthorizedAccessException("Impossible de s'authentifier à l'API");
                }

                LogService.Log($"[API] POST {endpoint}");
                LogService.Log($"[API] Data: {JsonSerializer.Serialize(data)}");
                
                var response = await _httpClient.PostAsJsonAsync(endpoint, data);
                
                LogService.Log($"[API] Status Code: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    LogService.Log($"[API] ❌ Erreur {response.StatusCode}: {errorContent}");
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    LogService.Log($"[API] ✅ Réponse: {content}");
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                LogService.Log($"[API] ❌ Exception POST {endpoint}: {ex.GetType().Name}");
                LogService.Log($"[API] Message: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Effectue une requête PUT générique
        /// </summary>
        public async Task<bool> PutAsync<T>(string endpoint, T data)
        {
            try
            {
                LogService.Log($"[API] PUT Request to: {endpoint}");
                
                if (!await EnsureAuthenticatedAsync())
                {
                    throw new UnauthorizedAccessException("Impossible de s'authentifier à l'API");
                }

                var response = await _httpClient.PutAsJsonAsync(endpoint, data);
                
                LogService.Log($"[API] PUT Response Status: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    LogService.Log($"[API] PUT Error Content: {errorContent}");
                }
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                LogService.Log($"[API] ❌ Erreur PUT {endpoint}: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Erreur PUT {endpoint}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Effectue une requête DELETE
        /// </summary>
        public async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                if (!await EnsureAuthenticatedAsync())
                {
                    throw new UnauthorizedAccessException("Impossible de s'authentifier à l'API");
                }

                var response = await _httpClient.DeleteAsync(endpoint);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur DELETE {endpoint}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Vérifie si la connexion à l'API est active
        /// </summary>
        public async Task<bool> IsConnectedAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[API] Test de connexion à {_httpClient.BaseAddress}");
                var response = await _httpClient.GetAsync("");
                System.Diagnostics.Debug.WriteLine($"[API] Connexion test: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[API] ❌ Erreur de connexion: {ex.Message}");
                return false;
            }
        }
    }
}
