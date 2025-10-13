using Applicatio_de_gestion.Interfaces;
using Applicatio_de_gestion.Models;
using Applicatio_de_gestion.Models.DTOs;

namespace Applicatio_de_gestion.Services
{
    /// <summary>
    /// Service spécialisé pour la gestion des personnes via l'API
    /// </summary>
    public class PersonneService
    {
        private readonly IApiService _apiService;

        public PersonneService(IApiService apiService)
        {
            _apiService = apiService;
        }

        /// <summary>
        /// Récupère la liste de toutes les personnes
        /// </summary>
        public async Task<ApiResponse<List<User>>> GetAllPersonnesAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[PersonneService] Récupération de la liste des personnes...");
                var personnes = await _apiService.GetAsync<List<PersonneDto>>("personnes");
                
                if (personnes != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[PersonneService] ✅ {personnes.Count} personnes récupérées");
                    var users = personnes.Select(p => p.ToUser()).ToList();
                    return ApiResponse<List<User>>.SuccessResponse(users);
                }

                System.Diagnostics.Debug.WriteLine($"[PersonneService] ❌ Aucune donnée reçue");
                return ApiResponse<List<User>>.ErrorResponse("Aucune donnée reçue de l'API");
            }
            catch (UnauthorizedAccessException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PersonneService] ❌ Erreur auth: {ex.Message}");
                return ApiResponse<List<User>>.ErrorResponse($"Erreur d'authentification: {ex.Message}", 401);
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PersonneService] ❌ Erreur réseau: {ex.Message}");
                return ApiResponse<List<User>>.ErrorResponse($"Erreur réseau: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[PersonneService] ❌ Erreur: {ex.GetType().Name} - {ex.Message}");
                return ApiResponse<List<User>>.ErrorResponse($"Erreur: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Récupère une personne par son ID
        /// </summary>
        public async Task<ApiResponse<User>> GetPersonneByIdAsync(int id)
        {
            try
            {
                var personne = await _apiService.GetAsync<PersonneDto>($"/personnes/{id}");
                
                if (personne != null)
                {
                    return ApiResponse<User>.SuccessResponse(personne.ToUser());
                }

                return ApiResponse<User>.ErrorResponse("Personne non trouvée", 404);
            }
            catch (UnauthorizedAccessException ex)
            {
                return ApiResponse<User>.ErrorResponse($"Erreur d'authentification: {ex.Message}", 401);
            }
            catch (HttpRequestException ex)
            {
                return ApiResponse<User>.ErrorResponse($"Erreur réseau: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse<User>.ErrorResponse($"Erreur: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Crée une nouvelle personne
        /// </summary>
        public async Task<ApiResponse<int>> CreatePersonneAsync(CreatePersonneDto createDto)
        {
            try
            {
                LogService.Log($"[PersonneService] Création d'une personne: {createDto.Prenom} {createDto.Nom}");
                
                var success = await _apiService.PostAsync("personnes", createDto);
                
                if (success)
                {
                    LogService.Log($"[PersonneService] ✅ Personne créée avec succès");
                    return ApiResponse<int>.SuccessResponse(0, 201);
                }

                LogService.Log($"[PersonneService] ❌ Échec de la création");
                return ApiResponse<int>.ErrorResponse("Échec de la création de la personne");
            }
            catch (UnauthorizedAccessException ex)
            {
                LogService.Log($"[PersonneService] ❌ Erreur auth: {ex.Message}");
                return ApiResponse<int>.ErrorResponse($"Erreur d'authentification: {ex.Message}", 401);
            }
            catch (HttpRequestException ex)
            {
                LogService.Log($"[PersonneService] ❌ Erreur réseau: {ex.Message}");
                return ApiResponse<int>.ErrorResponse($"Erreur réseau: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                LogService.Log($"[PersonneService] ❌ Erreur: {ex.GetType().Name} - {ex.Message}");
                return ApiResponse<int>.ErrorResponse($"Erreur: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Met à jour une personne existante
        /// </summary>
        public async Task<ApiResponse<bool>> UpdatePersonneAsync(int id, UpdatePersonneDto updateDto)
        {
            try
            {
                LogService.Log($"[PersonneService] Mise à jour de la personne ID {id}: {updateDto.Prenom} {updateDto.Nom}");
                
                var success = await _apiService.PutAsync($"personnes/{id}", updateDto);
                
                if (success)
                {
                    LogService.Log($"[PersonneService] ✅ Personne mise à jour avec succès");
                    return ApiResponse<bool>.SuccessResponse(true);
                }

                LogService.Log($"[PersonneService] ❌ Échec de la mise à jour");
                return ApiResponse<bool>.ErrorResponse("Échec de la mise à jour de la personne");
            }
            catch (UnauthorizedAccessException ex)
            {
                LogService.Log($"[PersonneService] ❌ Erreur auth: {ex.Message}");
                return ApiResponse<bool>.ErrorResponse($"Erreur d'authentification: {ex.Message}", 401);
            }
            catch (HttpRequestException ex)
            {
                LogService.Log($"[PersonneService] ❌ Erreur réseau: {ex.Message}");
                return ApiResponse<bool>.ErrorResponse($"Erreur réseau: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                LogService.Log($"[PersonneService] ❌ Erreur: {ex.GetType().Name} - {ex.Message}");
                return ApiResponse<bool>.ErrorResponse($"Erreur: {ex.Message}", 500);
            }
        }

        /// <summary>
        /// Supprime une personne
        /// </summary>
        public async Task<ApiResponse<bool>> DeletePersonneAsync(int id)
        {
            try
            {
                var success = await _apiService.DeleteAsync($"/personnes/{id}");
                
                if (success)
                {
                    return ApiResponse<bool>.SuccessResponse(true);
                }

                return ApiResponse<bool>.ErrorResponse("Échec de la suppression");
            }
            catch (UnauthorizedAccessException ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Erreur d'authentification: {ex.Message}", 401);
            }
            catch (HttpRequestException ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Erreur réseau: {ex.Message}", 500);
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse($"Erreur: {ex.Message}", 500);
            }
        }
    }
}
