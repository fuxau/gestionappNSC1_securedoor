using System.Text.Json.Serialization;

namespace Applicatio_de_gestion.Models.DTOs
{
    /// <summary>
    /// DTO pour la table porte de l'API
    /// </summary>
    public class PorteDto
    {
        [JsonPropertyName("id_porte")]
        public int IdPorte { get; set; }

        [JsonPropertyName("code_porte")]
        public string CodePorte { get; set; } = string.Empty;

        [JsonPropertyName("nom")]
        public string? Nom { get; set; }

        [JsonPropertyName("emplacement")]
        public string? Emplacement { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("actif")]
        public int Actif { get; set; } = 1;

        /// <summary>
        /// Convertit le DTO en modèle Door de l'application
        /// </summary>
        public Door ToDoor()
        {
            return new Door
            {
                Id = IdPorte,
                Nom = Nom ?? string.Empty,
                Emplacement = Emplacement ?? string.Empty,
                EstActive = Actif == 1,
                Statut = "Inconnue"
            };
        }
    }
}
