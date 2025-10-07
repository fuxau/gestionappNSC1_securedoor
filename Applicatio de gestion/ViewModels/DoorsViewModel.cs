using System.Collections.ObjectModel;
using System.Windows.Input;
using Applicatio_de_gestion.Models;

namespace Applicatio_de_gestion.ViewModels
{
    public class DoorsViewModel : BaseViewModel
    {
        public DoorsViewModel()
        {
            Title = "État des Portes";
            Doors = new ObservableCollection<Door>();
            
            RefreshCommand = new Command(async () => await RefreshDoors());
            ToggleDoorCommand = new Command<Door>(async (door) => await ToggleDoor(door));
            
            LoadDoors();
        }

        public ObservableCollection<Door> Doors { get; }

        private DateTime _lastUpdate = DateTime.Now;
        public DateTime LastUpdate
        {
            get => _lastUpdate;
            set => SetProperty(ref _lastUpdate, value);
        }

        private string _connectionStatus = "Connecté";
        public string ConnectionStatus
        {
            get => _connectionStatus;
            set => SetProperty(ref _connectionStatus, value);
        }

        public ICommand RefreshCommand { get; }
        public ICommand ToggleDoorCommand { get; }

        private void LoadDoors()
        {
            // Données de démonstration
            Doors.Add(new Door 
            { 
                Id = 1, 
                Nom = "Entrée Principale", 
                Emplacement = "Hall d'accueil",
                EstOuverte = false,
                Statut = "Fermée",
                DerniereActivite = DateTime.Now.AddMinutes(-15)
            });
            
            Doors.Add(new Door 
            { 
                Id = 2, 
                Nom = "Bureau Direction", 
                Emplacement = "Étage 2",
                EstOuverte = true,
                Statut = "Ouverte",
                DerniereActivite = DateTime.Now.AddMinutes(-5)
            });
            
            Doors.Add(new Door 
            { 
                Id = 3, 
                Nom = "Salle Serveur", 
                Emplacement = "Sous-sol",
                EstOuverte = false,
                Statut = "Fermée",
                DerniereActivite = DateTime.Now.AddHours(-2)
            });
            
            Doors.Add(new Door 
            { 
                Id = 4, 
                Nom = "Laboratoire", 
                Emplacement = "Étage 1",
                EstOuverte = false,
                Statut = "Fermée",
                DerniereActivite = DateTime.Now.AddMinutes(-30)
            });
        }

        private async Task RefreshDoors()
        {
            IsBusy = true;
            
            // Simulation de rafraîchissement des données
            await Task.Delay(1000);
            
            // Mise à jour aléatoire de quelques portes pour la démonstration
            var random = new Random();
            foreach (var door in Doors)
            {
                if (random.Next(0, 4) == 0) // 25% de chance de changement
                {
                    door.EstOuverte = !door.EstOuverte;
                    door.Statut = door.EstOuverte ? "Ouverte" : "Fermée";
                    door.DerniereActivite = DateTime.Now;
                }
            }
            
            LastUpdate = DateTime.Now;
            IsBusy = false;
        }

        private async Task ToggleDoor(Door door)
        {
            if (door == null) return;
            
            // Simulation de commande de porte
            await Task.Delay(500);
            
            door.EstOuverte = !door.EstOuverte;
            door.Statut = door.EstOuverte ? "Ouverte" : "Fermée";
            door.DerniereActivite = DateTime.Now;
        }
    }
}
