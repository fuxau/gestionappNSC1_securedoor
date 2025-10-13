# Application de Gestion NFC

Une application de gestion moderne développée avec .NET MAUI et architecture MVVM, conçue pour la gestion future de systèmes NFC, contrôle d'accès et surveillance des portes.

## 🎯 Objectif

Cette application fournit une interface utilisateur complète en architecture MVVM pour préparer les futures intégrations avec :
- Lecteur NFC SL500A-USB
- APIs de gestion
- Communication MQTT
- Base de données

## 🏗️ Architecture

### Structure MVVM
```
├── Models/              # Modèles de données
│   ├── User.cs         # Modèle utilisateur
│   ├── Door.cs         # Modèle porte
│   └── NFCCard.cs      # Modèle carte NFC
├── ViewModels/         # ViewModels
│   ├── BaseViewModel.cs
│   ├── MainViewModel.cs
│   ├── CardsViewModel.cs
│   ├── DoorsViewModel.cs
│   └── UsersViewModel.cs
├── Views/              # Pages de l'interface utilisateur
│   ├── CardsPage.xaml
│   ├── DoorsPage.xaml
│   └── UsersPage.xaml
├── Converters/         # Convertisseurs XAML
└── Interfaces/         # Interfaces pour futures intégrations
```

## 🚀 Fonctionnalités Actuelles

### 📊 Tableau de Bord Principal
- Vue d'ensemble des statistiques
- Nombre d'utilisateurs actifs
- Cartes NFC en service
- État des portes en temps réel
- Navigation rapide vers les sections

### 📱 Gestion des Cartes NFC
- Interface pour la lecture de cartes (simulation)
- Ajout de nouvelles cartes
- Association cartes-utilisateurs
- Écriture sur les cartes (simulation)
- Suppression et gestion des cartes

### 🚪 Surveillance des Portes
- Affichage de l'état des portes (ouvert/fermé)
- Contrôle manuel des portes
- Historique des activités
- Rafraîchissement en temps réel
- Indicateurs visuels d'état

### 👥 Gestion des Utilisateurs
- ✅ Création de nouveaux utilisateurs via l'API
- ✅ Modification des utilisateurs existants (nom, prénom, niveau d'accès, email, téléphone)
- ✅ Gestion des niveaux d'accès
- ✅ Association avec les cartes NFC
- ✅ Suppression d'utilisateurs
- ✅ Recherche et filtrage en temps réel
- 📄 Voir [MODIFICATION_UTILISATEURS.md](MODIFICATION_UTILISATEURS.md) pour les détails de la fonctionnalité d'édition

## 🔧 Prérequis

- .NET 9.0 ou supérieur
- Visual Studio 2022 ou JetBrains Rider
- macOS (actuellement configuré pour macOS Catalyst)

## 🛠️ Installation et Exécution

1. **Cloner le projet**
   ```bash
   git clone [url-du-repo]
   cd "Applicatio de gestion"
   ```

2. **Restaurer les dépendances**
   ```bash
   dotnet restore
   ```

3. **Compiler l'application**
   ```bash
   dotnet build
   ```

4. **Exécuter l'application**
   ```bash
   dotnet run --framework net9.0-maccatalyst
   ```

## 🔮 Intégrations

### ✅ API (IApiService) - **IMPLÉMENTÉE**
- ✅ Communication avec l'API NSC1
- ✅ Authentification JWT automatique
- ✅ Synchronisation des données en temps réel
- ✅ Gestion des erreurs réseau avec notifications
- ✅ Rafraîchissement automatique toutes les 30 secondes
- ✅ Récupération de la liste des personnes (GET)
- ✅ Création de nouvelles personnes (POST)
- ✅ Mise à jour des personnes existantes (PUT)
- ✅ Suppression de personnes (DELETE)
- 📄 Voir [API_INTEGRATION.md](Applicatio%20de%20gestion/API_INTEGRATION.md) pour plus de détails

### 📡 NFC (INFCService) - **À IMPLÉMENTER**
- Support du lecteur SL500A-USB
- Lecture/écriture de cartes MIFARE
- Détection automatique des cartes
- Gestion des événements NFC

### 📨 MQTT (IMqttService)
- Communication IoT en temps réel
- Publication d'événements
- Abonnement aux topics
- Gestion des connexions

### 🗄️ Base de Données (IDatabaseService)
- Persistance des données
- Gestion des utilisateurs et cartes
- Historique des accès
- Sauvegarde et synchronisation

## 📱 Navigation

L'application utilise Shell pour la navigation avec :
- **Tableau de Bord** : Vue principale avec statistiques
- **Gestion** : Cartes NFC et utilisateurs
- **Surveillance** : État des portes

## 🎨 Interface Utilisateur

- Design moderne avec Material Design
- Couleurs cohérentes et accessibles
- Indicateurs visuels intuitifs
- Responsive design
- Support des thèmes sombres/clairs

## 🔧 Développement

### Ajouter une Nouvelle Page
1. Créer le modèle dans `Models/`
2. Créer le ViewModel dans `ViewModels/`
3. Créer la page XAML dans `Views/`
4. Configurer la navigation dans `AppShell.xaml`

### Ajouter une Intégration
1. Implémenter l'interface correspondante dans `Interfaces/`
2. Créer le service dans un nouveau dossier `Services/`
3. Enregistrer le service dans `MauiProgram.cs`
4. Injecter dans les ViewModels nécessaires

## 📋 Données de Démonstration

L'application inclut des données de démonstration pour :
- 3 utilisateurs avec différents niveaux d'accès
- 2 cartes NFC assignées
- 4 portes avec différents états
- Statistiques simulées

## 🚨 Notes Importantes

- **Version actuelle** : Interface utilisateur uniquement (MVVM)
- **Fonctionnalités techniques** : À implémenter selon les besoins
- **Plateforme** : Configuré pour macOS Catalyst
- **Production** : Nécessite l'implémentation des services réels

## 📞 Support

Pour toute question ou demande d'amélioration, veuillez créer une issue dans le repository du projet.

---

**Version** : 1.1.0  
**Dernière mise à jour** : 13 octobre 2025  
**Développé avec** : .NET MAUI 9.0

## 📝 Changelog

### Version 1.1.0 (13 octobre 2025)
- ✅ Ajout de la fonctionnalité de modification des utilisateurs
- ✅ Nouveau modal d'édition avec tous les champs modifiables
- ✅ Intégration complète avec l'API (PUT /personnes/{id})
- ✅ Bouton d'édition dans la liste des utilisateurs
- ✅ Validation des champs et gestion des erreurs
- ✅ Rafraîchissement automatique après modification

### Version 1.0.0 (Septembre 2025)
- Interface utilisateur complète en MVVM
- Intégration API avec authentification JWT
- Gestion des utilisateurs (création, suppression)
- Gestion des cartes NFC
- Surveillance des portes
