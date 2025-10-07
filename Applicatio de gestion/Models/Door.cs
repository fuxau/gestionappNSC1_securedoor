namespace Applicatio_de_gestion.Models
{
    public class Door
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Emplacement { get; set; } = string.Empty;
        public bool EstOuverte { get; set; } = false;
        public DateTime DerniereActivite { get; set; } = DateTime.Now;
        public string Statut { get; set; } = "Fermée";
        public bool EstActive { get; set; } = true;
    }
}
