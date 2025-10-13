using System.Text.Json.Serialization;

namespace Applicatio_de_gestion.Models.DTOs
{
    /// <summary>
    /// DTO pour la mise à jour d'une personne existante
    /// </summary>
    public class UpdatePersonneDto
    {
        [JsonPropertyName("prenom")]
        public string Prenom { get; set; } = string.Empty;

        [JsonPropertyName("nom")]
        public string Nom { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("organisation")]
        public string? Organisation { get; set; }

        [JsonPropertyName("motif_demande")]
        public string? MotifDemande { get; set; }

        [JsonPropertyName("date_naissance")]
        public string? DateNaissance { get; set; }

        [JsonPropertyName("telephone")]
        public string? Telephone { get; set; }

        [JsonPropertyName("adresse")]
        public string? Adresse { get; set; }

        [JsonPropertyName("uid_carte")]
        public string? UidCarte { get; set; }

        [JsonPropertyName("type_personne")]
        public string TypePersonne { get; set; } = "autre";
    }
}
