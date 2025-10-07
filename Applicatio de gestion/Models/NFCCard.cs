namespace Applicatio_de_gestion.Models
{
    public class NFCCard
    {
        public int Id { get; set; }
        public string Uid { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string TypeCarte { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public DateTime? DateExpiration { get; set; }
        public bool EstActive { get; set; } = true;
        public string? DonneesPersonnalisees { get; set; }
        
        // Navigation property
        public User? User { get; set; }
    }
}
