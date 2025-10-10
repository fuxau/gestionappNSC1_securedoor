using System.Text.Json.Serialization;

namespace Applicatio_de_gestion.Models.DTOs
{
    /// <summary>
    /// DTO pour la table personne de l'API
    /// </summary>
    public class PersonneDto
    {
        [JsonPropertyName("id_personne")]
        public int IdPersonne { get; set; }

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

        [JsonPropertyName("actif")]
        public int Actif { get; set; } = 1;

        [JsonPropertyName("type_personne")]
        public string TypePersonne { get; set; } = "autre";

        [JsonPropertyName("date_creation")]
        public string? DateCreation { get; set; }

        /// <summary>
        /// Convertit le DTO en modèle User de l'application
        /// </summary>
        public User ToUser()
        {
            return new User
            {
                Id = IdPersonne,
                Nom = Nom,
                Prenom = Prenom,
                UidCarte = UidCarte,
                EstActif = Actif == 1,
                AccesNecessaire = TypePersonne,
                DateCreation = DateTime.TryParse(DateCreation, out var date) ? date : DateTime.Now
            };
        }

        /// <summary>
        /// Crée un DTO à partir d'un modèle User
        /// </summary>
        public static PersonneDto FromUser(User user)
        {
            return new PersonneDto
            {
                IdPersonne = user.Id,
                Prenom = user.Prenom,
                Nom = user.Nom,
                UidCarte = user.UidCarte,
                Actif = user.EstActif ? 1 : 0,
                TypePersonne = user.AccesNecessaire
            };
        }
    }
}
