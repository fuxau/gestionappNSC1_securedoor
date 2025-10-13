# Plan de Tests - Modification des Utilisateurs

## 🎯 Objectif des Tests

Valider que la fonctionnalité de modification des utilisateurs fonctionne correctement dans tous les scénarios.

## 📋 Checklist de Tests

### ✅ Tests d'Interface Utilisateur

#### Test 1 : Affichage du Bouton d'Édition
- [ ] Le bouton ✏️ (orange) est visible dans chaque ligne utilisateur
- [ ] Le bouton est positionné entre le bouton 📱 et le bouton 🗑️
- [ ] Le bouton a la bonne couleur (`#FF9F0A`)
- [ ] Le bouton est cliquable

#### Test 2 : Ouverture du Modal
- [ ] Cliquer sur ✏️ ouvre le modal d'édition
- [ ] Le modal s'affiche avec un fond sombre semi-transparent
- [ ] Le titre "Modifier l'Utilisateur" est affiché
- [ ] Le bouton ✕ de fermeture est visible

#### Test 3 : Pré-remplissage des Champs
- [ ] Le champ "Nom" contient le nom actuel de l'utilisateur
- [ ] Le champ "Prénom" contient le prénom actuel
- [ ] Le champ "Niveau d'accès" contient le niveau actuel
- [ ] La carte NFC actuelle est affichée (ou "Non assignée")
- [ ] Les champs Email et Téléphone sont vides (non disponibles dans User)

#### Test 4 : Fermeture du Modal
- [ ] Cliquer sur ✕ ferme le modal sans sauvegarder
- [ ] Cliquer en dehors du modal le ferme sans sauvegarder
- [ ] Les champs sont réinitialisés après fermeture

### ✅ Tests de Validation

#### Test 5 : Validation des Champs Obligatoires
- [ ] Vider le champ "Nom" et cliquer "Enregistrer" → Message d'erreur
- [ ] Vider le champ "Prénom" et cliquer "Enregistrer" → Message d'erreur
- [ ] Vider le champ "Niveau d'accès" et cliquer "Enregistrer" → Message d'erreur
- [ ] Remplir tous les champs obligatoires → Pas d'erreur de validation

#### Test 6 : Champs Optionnels
- [ ] Laisser "Email" vide → Modification acceptée
- [ ] Laisser "Téléphone" vide → Modification acceptée
- [ ] Remplir "Email" avec une valeur → Modification acceptée
- [ ] Remplir "Téléphone" avec une valeur → Modification acceptée

### ✅ Tests Fonctionnels

#### Test 7 : Modification Simple
**Scénario** : Modifier uniquement le nom
- [ ] Ouvrir le modal d'édition
- [ ] Changer le nom
- [ ] Cliquer "Enregistrer les modifications"
- [ ] Vérifier le message de succès
- [ ] Vérifier que le modal se ferme
- [ ] Vérifier que la liste se rafraîchit
- [ ] Vérifier que le nouveau nom est affiché

#### Test 8 : Modification Multiple
**Scénario** : Modifier plusieurs champs à la fois
- [ ] Ouvrir le modal d'édition
- [ ] Changer le nom, prénom et niveau d'accès
- [ ] Ajouter un email et un téléphone
- [ ] Cliquer "Enregistrer les modifications"
- [ ] Vérifier le message de succès
- [ ] Vérifier que toutes les modifications sont prises en compte

#### Test 9 : Modification du Niveau d'Accès
**Scénario** : Changer le type de personne
- [ ] Ouvrir le modal d'édition
- [ ] Changer "Niveau 1" en "Administrateur"
- [ ] Enregistrer
- [ ] Vérifier que le badge de niveau d'accès est mis à jour

#### Test 10 : Annulation de Modification
**Scénario** : Modifier puis annuler
- [ ] Ouvrir le modal d'édition
- [ ] Modifier plusieurs champs
- [ ] Cliquer sur ✕ pour fermer sans sauvegarder
- [ ] Vérifier que les modifications ne sont pas appliquées
- [ ] Rouvrir le modal
- [ ] Vérifier que les anciennes valeurs sont toujours présentes

### ✅ Tests d'Intégration API

#### Test 11 : Modification avec API Active
**Prérequis** : Connexion à l'API NSC1
- [ ] Vérifier que l'indicateur de connexion est vert
- [ ] Modifier un utilisateur
- [ ] Vérifier que la requête PUT est envoyée
- [ ] Vérifier que l'API répond avec succès (200 OK)
- [ ] Vérifier que les logs montrent la requête

#### Test 12 : Authentification JWT
**Scénario** : Vérifier l'authentification automatique
- [ ] Modifier un utilisateur
- [ ] Vérifier dans les logs que le token JWT est utilisé
- [ ] Si le token est expiré, vérifier qu'il est renouvelé automatiquement
- [ ] Vérifier que la modification réussit malgré le renouvellement

#### Test 13 : Erreur d'Authentification
**Scénario** : Token invalide
- [ ] Simuler un token invalide (si possible)
- [ ] Tenter une modification
- [ ] Vérifier le message d'erreur d'authentification
- [ ] Vérifier que l'application tente de se reconnecter

#### Test 14 : Erreur Réseau
**Scénario** : Pas de connexion à l'API
- [ ] Désactiver la connexion réseau
- [ ] Tenter une modification
- [ ] Vérifier le message d'erreur réseau
- [ ] Réactiver la connexion
- [ ] Vérifier que la modification fonctionne à nouveau

#### Test 15 : Utilisateur Non Trouvé
**Scénario** : L'utilisateur n'existe plus dans l'API
- [ ] Supprimer un utilisateur via l'API directement
- [ ] Tenter de le modifier dans l'application
- [ ] Vérifier le message d'erreur approprié

### ✅ Tests de Performance

#### Test 16 : Rafraîchissement Automatique
- [ ] Modifier un utilisateur
- [ ] Attendre 30 secondes
- [ ] Vérifier que la liste se rafraîchit automatiquement
- [ ] Vérifier que les modifications sont toujours visibles

#### Test 17 : Modification Rapide
**Scénario** : Modifier plusieurs utilisateurs rapidement
- [ ] Modifier un premier utilisateur
- [ ] Immédiatement modifier un second utilisateur
- [ ] Vérifier que les deux modifications sont prises en compte
- [ ] Vérifier qu'il n'y a pas de conflit

#### Test 18 : Temps de Réponse
- [ ] Mesurer le temps entre le clic sur "Enregistrer" et le message de succès
- [ ] Vérifier que c'est < 3 secondes (avec connexion normale)
- [ ] Vérifier que l'indicateur de chargement (IsBusy) s'affiche

### ✅ Tests de Recherche et Filtrage

#### Test 19 : Modification après Recherche
**Scénario** : Rechercher puis modifier
- [ ] Utiliser la barre de recherche pour trouver un utilisateur
- [ ] Modifier cet utilisateur
- [ ] Vérifier que la modification réussit
- [ ] Vérifier que le filtre de recherche est maintenu

#### Test 20 : Recherche après Modification
**Scénario** : Modifier puis rechercher
- [ ] Modifier le nom d'un utilisateur
- [ ] Rechercher avec l'ancien nom → Pas de résultat
- [ ] Rechercher avec le nouveau nom → Utilisateur trouvé

### ✅ Tests de Cas Limites

#### Test 21 : Caractères Spéciaux
**Scénario** : Utiliser des caractères spéciaux
- [ ] Modifier avec des accents (é, è, à, ç)
- [ ] Modifier avec des apostrophes (O'Brien)
- [ ] Modifier avec des tirets (Jean-Pierre)
- [ ] Vérifier que tout fonctionne correctement

#### Test 22 : Champs Longs
**Scénario** : Utiliser des valeurs très longues
- [ ] Entrer un nom très long (> 50 caractères)
- [ ] Entrer un email très long
- [ ] Vérifier le comportement (troncature, erreur, etc.)

#### Test 23 : Modification Identique
**Scénario** : Sauvegarder sans modifier
- [ ] Ouvrir le modal d'édition
- [ ] Ne rien modifier
- [ ] Cliquer "Enregistrer"
- [ ] Vérifier que la requête est envoyée
- [ ] Vérifier qu'il n'y a pas d'erreur

#### Test 24 : Utilisateurs Multiples
**Scénario** : Modifier différents utilisateurs
- [ ] Modifier l'utilisateur A
- [ ] Modifier l'utilisateur B
- [ ] Modifier l'utilisateur C
- [ ] Vérifier que chaque modification est indépendante
- [ ] Vérifier qu'il n'y a pas de mélange de données

### ✅ Tests de Logs et Débogage

#### Test 25 : Logs de Modification
- [ ] Modifier un utilisateur
- [ ] Vérifier les logs dans la console
- [ ] Vérifier que l'ID de l'utilisateur est loggé
- [ ] Vérifier que les données envoyées sont loggées
- [ ] Vérifier que la réponse de l'API est loggée

#### Test 26 : Messages d'Erreur Détaillés
- [ ] Provoquer différentes erreurs
- [ ] Vérifier que chaque erreur a un message clair
- [ ] Vérifier que les logs contiennent des détails supplémentaires

## 📊 Résultats des Tests

### Template de Rapport

```
Date du test : __/__/____
Testeur : _______________
Version : 1.1.0

Tests réussis : __ / 26
Tests échoués : __ / 26
Taux de réussite : ___%

Bugs identifiés :
1. _______________
2. _______________
3. _______________

Améliorations suggérées :
1. _______________
2. _______________
3. _______________
```

## 🐛 Bugs Connus

_Aucun bug connu pour le moment_

## ✅ Tests Prioritaires

Si vous avez peu de temps, concentrez-vous sur ces tests critiques :

1. **Test 7** : Modification Simple
2. **Test 11** : Modification avec API Active
3. **Test 5** : Validation des Champs Obligatoires
4. **Test 14** : Erreur Réseau
5. **Test 4** : Fermeture du Modal

## 🔄 Tests de Régression

À effectuer après chaque modification du code :

- [ ] Test 7 : Modification Simple
- [ ] Test 11 : Modification avec API Active
- [ ] Test 5 : Validation des Champs Obligatoires

## 📝 Notes de Test

### Environnement de Test Recommandé

- **OS** : Windows 10/11
- **Framework** : .NET 9.0
- **API** : https://kasalali.alwaysdata.net/API_NSC1/
- **Connexion** : Stable, > 1 Mbps

### Données de Test

Créer des utilisateurs de test avec :
- Noms courts et longs
- Avec et sans cartes NFC
- Différents niveaux d'accès
- Avec et sans email/téléphone

### Outils de Test

- **Logs** : Console de débogage Visual Studio
- **API** : Postman ou curl pour tester l'API directement
- **Réseau** : Désactiver/activer le Wi-Fi pour tester les erreurs réseau

## 🎯 Critères de Succès

La fonctionnalité est considérée comme validée si :

- ✅ Tous les tests d'interface passent
- ✅ Tous les tests de validation passent
- ✅ Au moins 90% des tests fonctionnels passent
- ✅ Les tests d'intégration API passent avec une API active
- ✅ Aucun bug critique n'est identifié

---

**Date de création** : 13 octobre 2025  
**Version du plan** : 1.0  
**Statut** : Prêt pour les tests
