using System.Text.Json.Serialization;

namespace Applicatio_de_gestion.Models
{
    /// <summary>
    /// Réponse de l'API lors de l'authentification JWT
    /// </summary>
    public class JwtTokenResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;
    }
}
