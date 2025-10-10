# 🚀 Guide de Démarrage Rapide - Intégration API

## ✅ Statut de l'intégration

L'intégration API est **complète et fonctionnelle** ! Voici ce qui a été implémenté :

### Fonctionnalités disponibles
- ✅ **Authentification JWT automatique**
- ✅ **Récupération de la liste des personnes** depuis l'API
- ✅ **Création de nouvelles personnes** dans la base de données
- ✅ **Notifications visuelles** pour succès et erreurs
- ✅ **Rafraîchissement automatique** toutes les 30 secondes
- ✅ **Indicateur de connexion** sur le tableau de bord
- ✅ **Gestion automatique du token** (renouvellement avant expiration)

## 🏃 Démarrage rapide

### 1. Restaurer les packages
```bash
cd "Applicatio de gestion"
dotnet restore
```

### 2. Compiler le projet
```bash
dotnet build
```

### 3. Lancer l'application
```bash
# Pour macOS
dotnet run --framework net9.0-maccatalyst

# Pour Windows
dotnet run --framework net9.0-windows10.0.19041.0
```

## 📱 Utilisation de l'application

### Tableau de Bord
1. Au démarrage, l'application teste automatiquement la connexion à l'API
2. Le statut de connexion s'affiche : **"✅ API Connectée"** ou **"❌ API Non disponible"**
3. Les statistiques (nombre d'utilisateurs, cartes actives) sont chargées depuis l'API

### Gestion des Utilisateurs
1. Naviguez vers **"Gestion" > "Utilisateurs"**
2. La liste des utilisateurs se charge automatiquement depuis l'API
3. Le statut de connexion s'affiche en haut : **"✅ Connecté - X utilisateurs"**

#### Créer un nouvel utilisateur
1. Cliquez sur **"+ Nouvel Utilisateur"**
2. Remplissez les champs obligatoires :
   - Nom
   - Prénom
   - Type de personne (eleve, admin, personnel, visiteur, autre)
3. Champs optionnels :
   - Email
   - Téléphone
   - UID Carte NFC
4. Cliquez sur **"Ajouter"**
5. Une notification de succès s'affiche : **"✅ [Prénom] [Nom] ajouté(e) avec succès"**
6. La liste se rafraîchit automatiquement

#### Rafraîchissement manuel
- Cliquez sur le bouton **"Rafraîchir"** pour synchroniser immédiatement

## 🔧 Configuration API

### Informations de connexion (déjà configurées)
- **URL** : `http://kasalali.alwaysdata.net/API_NSC1`
- **Username** : `NSC1_API`
- **Password** : `Jone_Porte!87-/`
- **Token JWT** : Valide 3600 secondes (1 heure)

### Modification de la configuration
Si vous devez modifier les paramètres de l'API, éditez :
```
Services/ApiService.cs
```

Lignes à modifier :
```csharp
private const string BaseUrl = "http://kasalali.alwaysdata.net/API_NSC1";
private const string Username = "NSC1_API";
private const string Password = "Jone_Porte!87-/";
private const int TokenValiditySeconds = 3600;
```

## 📊 Structure des fichiers créés

```
Applicatio de gestion/
├── Services/
│   ├── ApiService.cs              # Service principal API avec JWT
│   └── PersonneService.cs         # Service spécialisé pour les personnes
├── Models/
│   ├── DTOs/
│   │   ├── PersonneDto.cs         # DTO pour la table personne
│   │   ├── CreatePersonneDto.cs   # DTO pour créer une personne
│   │   └── PorteDto.cs            # DTO pour la table porte
│   ├── ApiResponse.cs             # Classe de réponse générique
│   └── JwtTokenResponse.cs        # Réponse d'authentification
├── ViewModels/
│   ├── MainViewModel.cs           # Modifié pour afficher le statut API
│   └── UsersViewModel.cs          # Modifié pour utiliser l'API
├── API_INTEGRATION.md             # Documentation complète
└── QUICK_START.md                 # Ce fichier
```

## 🎯 Notifications visuelles

### Succès (✅)
- "Données synchronisées avec succès"
- "[Prénom] [Nom] ajouté(e) avec succès"
- "API Connectée"

### Erreurs (❌)
- "Erreur de connexion: [message]"
- "Erreur d'authentification: [message]"
- "Veuillez remplir tous les champs obligatoires"
- "API Non disponible"

## 🔄 Rafraîchissement automatique

Le `UsersViewModel` rafraîchit automatiquement les données toutes les **30 secondes**.

Pour modifier l'intervalle, éditez `ViewModels/UsersViewModel.cs` :
```csharp
private void SetupAutoRefresh()
{
    _refreshTimer = new System.Timers.Timer(30000); // Modifier ici (en millisecondes)
    // ...
}
```

## 🐛 Débogage

### Activer les logs de débogage
Les messages de débogage sont automatiquement affichés dans la console en mode DEBUG.

Vérifiez la fenêtre de sortie de votre IDE :
- **Visual Studio** : Output > Debug
- **Rider** : Debug > Console

### Messages de débogage typiques
```
Erreur d'authentification: [détails]
Erreur GET /personnes: [détails]
Erreur POST /personnes: [détails]
```

### Tester la connexion API manuellement
Vous pouvez tester l'API avec curl :

```bash
# 1. S'authentifier
curl -X POST http://kasalali.alwaysdata.net/API_NSC1/login \
  -H "Content-Type: application/json" \
  -d '{"username":"NSC1_API","password":"Jone_Porte!87-/"}'

# 2. Récupérer les personnes (remplacer YOUR_TOKEN)
curl -X GET http://kasalali.alwaysdata.net/API_NSC1/personnes \
  -H "Authorization: Bearer YOUR_TOKEN"
```

## 📝 Prochaines étapes

### Fonctionnalités à ajouter
1. **Gestion des portes** : Implémenter la récupération et création de portes
2. **Logs d'accès** : Afficher l'historique des accès
3. **Droits d'accès** : Gérer les permissions utilisateur-porte
4. **Mode offline** : Cache local avec synchronisation différée
5. **Suppression d'utilisateurs** : Intégrer avec l'API

### Améliorations possibles
1. **Toast natifs** : Remplacer DisplayAlert par des notifications toast
2. **Pagination** : Pour les grandes listes
3. **Recherche serveur** : Recherche côté API
4. **Cache intelligent** : Réduire les appels API
5. **Retry automatique** : En cas d'échec réseau

## 💡 Conseils

### Performance
- Le rafraîchissement automatique peut être désactivé en commentant `SetupAutoRefresh()` dans le constructeur de `UsersViewModel`
- Les données sont mises en cache localement jusqu'au prochain rafraîchissement

### Sécurité
- Le token JWT n'est pas stocké de manière sécurisée (pas de SecureStorage)
- Pour une version production, implémenter le stockage sécurisé du token

### Réseau
- L'application nécessite une connexion internet active
- En cas de perte de connexion, les notifications d'erreur s'affichent
- Le mode offline n'est pas encore implémenté

## 📞 Support

Pour toute question ou problème :
1. Consultez [API_INTEGRATION.md](API_INTEGRATION.md) pour la documentation complète
2. Vérifiez les logs de débogage dans la console
3. Testez la connexion API manuellement avec curl

---

**Version** : 1.0.0  
**Date** : Octobre 2025  
**Statut** : ✅ Opérationnel
