# Intégration API NSC1 - Documentation

## 📋 Vue d'ensemble

L'application est maintenant intégrée avec l'API NSC1 pour la gestion des personnes et des portes.

## 🔐 Configuration

### Informations de connexion
- **URL de base** : `https://kasalali.alwaysdata.net/API_NSC1` ⚠️ **HTTPS requis**
- **Username** : `NSC1_API`
- **Password** : `Jone_Porte!87-/`
- **Type d'authentification** : JWT (JSON Web Token)
- **Durée de validité du token** : 3600 secondes (1 heure)

### Base de données
- **Host** : `mysql-kasalali.alwaysdata.net`
- **Database** : `kasalali_neo_door`
- **phpMyAdmin** : https://phpmyadmin.alwaysdata.com
- **Login DB** : `kasalali`
- **Password DB** : `Blorboblibus`

## 🏗️ Architecture

### Services créés

#### 1. **ApiService** (`Services/ApiService.cs`)
Service principal pour la communication avec l'API :
- Gestion automatique de l'authentification JWT
- Renouvellement automatique du token (5 minutes avant expiration)
- Méthodes génériques : `GetAsync<T>`, `PostAsync<T>`, `PutAsync<T>`, `DeleteAsync`
- Vérification de connexion : `IsConnectedAsync()`

#### 2. **PersonneService** (`Services/PersonneService.cs`)
Service spécialisé pour la gestion des personnes :
- `GetAllPersonnesAsync()` - Récupère toutes les personnes
- `GetPersonneByIdAsync(int id)` - Récupère une personne par ID
- `CreatePersonneAsync(CreatePersonneDto)` - Crée une nouvelle personne
- `DeletePersonneAsync(int id)` - Supprime une personne

### Modèles de données

#### DTOs (Data Transfer Objects)
- **PersonneDto** : Mapping avec la table `personne` de l'API
- **CreatePersonneDto** : Pour la création de nouvelles personnes
- **PorteDto** : Mapping avec la table `porte`
- **JwtTokenResponse** : Réponse d'authentification

#### Modèles de réponse
- **ApiResponse<T>** : Encapsulation des réponses API avec gestion d'erreurs

## ✨ Fonctionnalités implémentées

### 1. Authentification automatique
- Le service s'authentifie automatiquement au premier appel
- Le token est renouvelé automatiquement avant expiration
- Gestion des erreurs d'authentification avec notifications

### 2. Gestion des personnes
- **Récupération** : Liste complète synchronisée avec l'API
- **Création** : Ajout de nouvelles personnes directement dans la base de données
- **Rafraîchissement automatique** : Toutes les 30 secondes
- **Notifications visuelles** : Succès et erreurs affichés à l'utilisateur

### 3. Indicateurs de connexion
- **MainViewModel** : Statut de connexion API sur le tableau de bord
- **UsersViewModel** : Indicateur de connexion en temps réel
- **Compteurs dynamiques** : Nombre d'utilisateurs et cartes actives depuis l'API

## 🎯 Utilisation dans les ViewModels

### Exemple : UsersViewModel

```csharp
public class UsersViewModel : BaseViewModel
{
    private readonly PersonneService _personneService;

    public UsersViewModel(PersonneService personneService)
    {
        _personneService = personneService;
        
        // Chargement initial
        _ = LoadUsersFromApi();
        
        // Rafraîchissement automatique
        SetupAutoRefresh();
    }

    private async Task LoadUsersFromApi()
    {
        var response = await _personneService.GetAllPersonnesAsync();
        
        if (response.Success && response.Data != null)
        {
            // Traiter les données
            foreach (var user in response.Data)
            {
                _allUsers.Add(user);
            }
        }
        else
        {
            // Gérer l'erreur
            await ShowToast(response.ErrorMessage, true);
        }
    }
}
```

## 📡 Endpoints disponibles

### Personnes
- `GET /personnes` - Liste toutes les personnes
- `GET /personnes/{id}` - Récupère une personne
- `POST /personnes` - Crée une personne
- `DELETE /personnes/{id}` - Supprime une personne

### Portes
- `POST /portes` - Crée une porte

### Logs d'accès
- `GET /acces_log` - Récupère les 100 derniers logs
- `POST /acces_log` - Ajoute un log

### Autres
- `POST /eleves` - Ajoute un élève
- `POST /personnels` - Ajoute un personnel
- `POST /roles` - Crée un rôle
- `POST /droit_acces` - Ajoute un droit d'accès

## 🔄 Rafraîchissement automatique

Le `UsersViewModel` est configuré pour rafraîchir automatiquement les données toutes les 30 secondes :

```csharp
private void SetupAutoRefresh()
{
    _refreshTimer = new System.Timers.Timer(30000); // 30 secondes
    _refreshTimer.Elapsed += async (sender, e) => await LoadUsersFromApi();
    _refreshTimer.AutoReset = true;
    _refreshTimer.Start();
}
```

## 🎨 Notifications visuelles

### Succès
- ✅ Connexion réussie
- ✅ Données synchronisées
- ✅ Personne créée avec succès

### Erreurs
- ❌ Erreur de connexion
- ❌ Erreur d'authentification
- ❌ Erreur réseau
- ❌ Champs obligatoires manquants

## 🛠️ Dépendances NuGet

Les packages suivants ont été ajoutés :
- `Microsoft.Extensions.Http` (9.0.0) - Pour HttpClient avec DI
- `System.Net.Http.Json` (9.0.0) - Pour les extensions JSON

## 🔧 Configuration de l'injection de dépendances

Dans `MauiProgram.cs` :

```csharp
// Configuration de HttpClient et ApiService
builder.Services.AddHttpClient<IApiService, ApiService>();

// Enregistrement des services
builder.Services.AddSingleton<PersonneService>();

// Enregistrement des ViewModels
builder.Services.AddTransient<MainViewModel>();
builder.Services.AddTransient<UsersViewModel>();
```

## 📊 Structure de la base de données

### Table `personne`
- `id_personne` (int, PK)
- `prenom` (varchar 45)
- `nom` (varchar 45)
- `email` (varchar 100, unique)
- `organisation` (varchar 100)
- `motif_demande` (varchar 512)
- `date_naissance` (date)
- `telephone` (varchar 20)
- `adresse` (varchar 255)
- `uid_carte` (varchar 64, unique)
- `actif` (tinyint)
- `type_personne` (enum: eleve, admin, personnel, visiteur, autre)
- `date_creation` (timestamp)

### Table `porte`
- `id_porte` (int, PK)
- `code_porte` (varchar 50, unique)
- `nom` (varchar 100)
- `emplacement` (varchar 255)
- `description` (varchar 255)
- `actif` (tinyint)

## 🚀 Prochaines étapes

### Fonctionnalités à implémenter
1. **Gestion des portes** : Intégration complète avec l'API
2. **Logs d'accès** : Affichage et création de logs
3. **Droits d'accès** : Gestion des permissions
4. **Mode offline** : Cache local avec synchronisation différée
5. **Notifications push** : Pour les événements en temps réel

### Améliorations possibles
1. **Pagination** : Pour les grandes listes
2. **Recherche côté serveur** : Optimisation des requêtes
3. **Cache intelligent** : Réduction des appels API
4. **Retry policy** : Gestion automatique des échecs temporaires
5. **Logging** : Traçabilité des appels API

## 📝 Notes importantes

- Le token JWT n'est pas stocké de manière sécurisée (SecureStorage) pour le moment
- Le rafraîchissement automatique peut être désactivé si nécessaire
- Les notifications utilisent `DisplayAlert` (à remplacer par un système de toast natif)
- L'API ne nécessite pas de CORS pour les appels depuis l'application mobile

## 🐛 Débogage

Pour activer les logs de débogage, vérifier les sorties dans :
- Visual Studio : Fenêtre "Output" > "Debug"
- Rider : Fenêtre "Debug" > "Console"

Les messages de débogage sont préfixés par :
- `Erreur d'authentification:`
- `Erreur GET /endpoint:`
- `Erreur POST /endpoint:`
