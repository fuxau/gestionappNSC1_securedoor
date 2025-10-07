using System.Collections.ObjectModel;
using System.Windows.Input;
using Applicatio_de_gestion.Models;

namespace Applicatio_de_gestion.ViewModels
{
    public class CardsViewModel : BaseViewModel
    {
        public CardsViewModel()
        {
            Title = "Gestion des Cartes NFC";
            Cards = new ObservableCollection<NFCCard>();
            
            AddCardCommand = new Command(async () => await AddCard());
            DeleteCardCommand = new Command<NFCCard>(async (card) => await DeleteCard(card));
            ReadCardCommand = new Command(async () => await ReadCard());
            WriteCardCommand = new Command<NFCCard>(async (card) => await WriteCard(card));
            
            LoadCards();
        }

        public ObservableCollection<NFCCard> Cards { get; }

        private string _newCardUid = string.Empty;
        public string NewCardUid
        {
            get => _newCardUid;
            set => SetProperty(ref _newCardUid, value);
        }

        private string _selectedUserName = string.Empty;
        public string SelectedUserName
        {
            get => _selectedUserName;
            set => SetProperty(ref _selectedUserName, value);
        }

        private bool _isReading;
        public bool IsReading
        {
            get => _isReading;
            set => SetProperty(ref _isReading, value);
        }

        private string _statusMessage = "Prêt";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddCardCommand { get; }
        public ICommand DeleteCardCommand { get; }
        public ICommand ReadCardCommand { get; }
        public ICommand WriteCardCommand { get; }

        private void LoadCards()
        {
            // Données de démonstration
            Cards.Add(new NFCCard 
            { 
                Id = 1, 
                Uid = "04:52:7A:B2:3C:80", 
                UserId = 1, 
                TypeCarte = "MIFARE Classic",
                User = new User { Nom = "Dupont", Prenom = "Jean" }
            });
            
            Cards.Add(new NFCCard 
            { 
                Id = 2, 
                Uid = "04:A3:2B:C1:5D:90", 
                UserId = 2, 
                TypeCarte = "MIFARE Classic",
                User = new User { Nom = "Martin", Prenom = "Marie" }
            });
        }

        private async Task AddCard()
        {
            if (string.IsNullOrWhiteSpace(NewCardUid) || string.IsNullOrWhiteSpace(SelectedUserName))
            {
                StatusMessage = "Veuillez remplir tous les champs";
                return;
            }

            var newCard = new NFCCard
            {
                Id = Cards.Count + 1,
                Uid = NewCardUid,
                TypeCarte = "MIFARE Classic",
                User = new User { Nom = SelectedUserName, Prenom = "Utilisateur" }
            };

            Cards.Add(newCard);
            NewCardUid = string.Empty;
            SelectedUserName = string.Empty;
            StatusMessage = "Carte ajoutée avec succès";
        }

        private async Task DeleteCard(NFCCard card)
        {
            if (card != null)
            {
                Cards.Remove(card);
                StatusMessage = $"Carte {card.Uid} supprimée";
            }
        }

        private async Task ReadCard()
        {
            IsReading = true;
            StatusMessage = "Lecture de la carte en cours...";
            
            // Simulation de lecture NFC
            await Task.Delay(2000);
            
            // Simulation d'une carte lue
            NewCardUid = "04:XX:XX:XX:XX:XX";
            StatusMessage = "Carte lue avec succès";
            IsReading = false;
        }

        private async Task WriteCard(NFCCard card)
        {
            if (card == null) return;
            
            StatusMessage = $"Écriture sur la carte {card.Uid}...";
            
            // Simulation d'écriture NFC
            await Task.Delay(1500);
            
            StatusMessage = "Données écrites sur la carte avec succès";
        }
    }
}
