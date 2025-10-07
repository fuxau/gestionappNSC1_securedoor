namespace Applicatio_de_gestion.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string AccesNecessaire { get; set; } = string.Empty;
        public string? UidCarte { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public bool EstActif { get; set; } = true;
    }
}
