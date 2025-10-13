# Documentation RFID - Lecteur SL500A-USB

Cette documentation décrit comment utiliser la classe `LecteurRfid` pour communiquer avec le lecteur RFID SL500A-USB dans une application .NET MAUI.

## ⚠️ Changements Importants

La méthode `GetCardID()` a été refactorisée pour mieux s'intégrer avec .NET MAUI :
- ❌ Plus de `MessageBox` ou `DisplayAlert` directement dans la classe
- ✅ Retourne maintenant un objet `RfidReadResult` avec les informations de succès/erreur
- ✅ Compatible avec l'architecture MVVM
- ✅ Permet d'afficher les erreurs dans l'interface utilisateur MAUI

## Utilisation dans un ViewModel

```csharp
using Applicatio_de_gestion.RFID;

public class MyViewModel : BaseViewModel
{
    private readonly LecteurRfid _lecteur;

    public MyViewModel()
    {
        _lecteur = new LecteurRfid
        {
            Port = 1,  // Numéro du port COM
            Baud = 19200
        };
    }

    public async Task ReadCardAsync()
    {
        try
        {
            // Lecture de la carte
            var result = await _lecteur.GetCardID();

            if (result.Success)
            {
                // Succès - afficher l'ID de la carte
                await Application.Current.MainPage.DisplayAlert(
                    "Succès", 
                    $"Carte lue : {result.CardId}", 
                    "OK");
            }
            else
            {
                // Erreur - afficher le message d'erreur
                await Application.Current.MainPage.DisplayAlert(
                    "Erreur", 
                    result.ErrorMessage, 
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert(
                "Erreur", 
                $"Erreur lors de la lecture : {ex.Message}", 
                "OK");
        }
    }
}
```

## Utilisation dans une Page (Code-behind)

```csharp
using Applicatio_de_gestion.RFID;

public partial class MyPage : ContentPage
{
    private readonly LecteurRfid _lecteur;

    public MyPage()
    {
        InitializeComponent();
        
        _lecteur = new LecteurRfid
        {
            Port = 1,
            Baud = 19200
        };
    }

    private async void OnReadCardClicked(object sender, EventArgs e)
    {
        var result = await _lecteur.GetCardID();

        if (result.Success)
        {
            CardIdLabel.Text = result.CardId;
            StatusLabel.Text = "Carte lue avec succès";
        }
        else
        {
            CardIdLabel.Text = "Erreur";
            StatusLabel.Text = result.ErrorMessage;
            
            // Optionnel : afficher une alerte
            await DisplayAlert("Erreur de lecture", result.ErrorMessage, "OK");
        }
    }
}
```

## Objet RfidReadResult

```csharp
public class RfidReadResult
{
    public bool Success { get; set; }        // true si la lecture a réussi
    public string? CardId { get; set; }      // ID de la carte (si succès)
    public string? ErrorMessage { get; set; } // Message d'erreur (si échec)
    public int StatusCode { get; set; }      // Code de statut retourné par le lecteur
}
```

## Codes d'erreur

| Code | Signification |
|------|---------------|
| 0 | Succès - Carte lue correctement |
| 1 | Erreur de vitesse du Port Série |
| 2 | Erreur de numéro du Port Série |
| 20 | Carte absente |
| Autre | Erreur inconnue |

## Configuration du lecteur

```csharp
var lecteur = new LecteurRfid
{
    Port = 1,      // Port COM (COM1, COM2, etc.)
    Baud = 19200   // Vitesse de communication (généralement 19200)
};

// Connexion manuelle au lecteur
int status = lecteur.connectionRs();
if (status == 0)
{
    Console.WriteLine("Connecté au lecteur RFID");
}

// Lecture d'une carte
var result = await lecteur.GetCardID();

// Fermeture de la connexion
lecteur.fermetureRs();
```

## Bonnes pratiques

1. **Gestion des ressources** : Fermez toujours la connexion après utilisation
   ```csharp
   try
   {
       var result = await lecteur.GetCardID();
       // ...
   }
   finally
   {
       lecteur.fermetureRs();
   }
   ```

2. **Pattern Singleton** : Partagez une instance du lecteur dans toute l'application
   ```csharp
   public static class RfidService
   {
       private static LecteurRfid? _instance;
       
       public static LecteurRfid Instance
       {
           get
           {
               if (_instance == null)
               {
                   _instance = new LecteurRfid { Port = 1, Baud = 19200 };
               }
               return _instance;
           }
       }
   }
   ```

3. **Injection de dépendances** : Créez une interface et un service
   ```csharp
   // Dans Interfaces/IRfidService.cs
   public interface IRfidService
   {
       Task<RfidReadResult> ReadCardAsync();
       bool Connect(int port, int baud);
       void Disconnect();
   }
   
   // Dans Services/RfidService.cs
   public class RfidService : IRfidService
   {
       private readonly LecteurRfid _lecteur;
       
       public RfidService()
       {
           _lecteur = new LecteurRfid();
       }
       
       // Implémentation...
   }
   
   // Dans MauiProgram.cs
   builder.Services.AddSingleton<IRfidService, RfidService>();
   ```

## Dépannage

### Le lecteur ne se connecte pas
- Vérifiez que le port COM est correct
- Vérifiez que le pilote MasterRD.dll est présent
- Essayez différentes vitesses de baud (9600, 19200, 38400)

### Lecture échoue avec "Carte absente"
- Assurez-vous que la carte est bien positionnée sur le lecteur
- Vérifiez que la carte est compatible (MIFARE Classic, etc.)

### Erreur "MasterRD.dll not found"
- Copiez la DLL dans le répertoire de sortie de l'application
- Vérifiez que la DLL correspond à l'architecture (x86/x64)

## Migration depuis l'ancienne version

Si vous utilisiez l'ancienne méthode `GetCardID()` qui retournait `string?`:

```csharp
// Ancien code
string? cardId = await lecteur.GetCardID();
if (cardId != null) { /* ... */ }

// Nouveau code (recommandé)
var result = await lecteur.GetCardID();
if (result.Success) 
{ 
    string cardId = result.CardId;
    // ...
}

// Alternative avec la méthode obsolète (non recommandée)
string? cardId = await lecteur.GetCardIDString();
if (cardId != null) { /* ... */ }
```

---

**Note** : La classe `LecteurRfid` communique avec le matériel via P/Invoke et nécessite la DLL `MasterRD.dll` fournie par le fabricant du lecteur.
