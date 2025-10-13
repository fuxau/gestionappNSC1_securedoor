# Guide d'Utilisation - Modification des Utilisateurs

## 🎯 Vue d'ensemble

Ce guide explique comment utiliser la nouvelle fonctionnalité de modification des utilisateurs dans l'onglet "Gestion" de l'application.

## 📍 Accès à la Fonctionnalité

1. Lancez l'application
2. Naviguez vers l'onglet **"Gestion"** dans le menu principal
3. La liste des utilisateurs s'affiche automatiquement

## ✏️ Modifier un Utilisateur

### Étape 1 : Ouvrir le Modal d'Édition

Dans la liste des utilisateurs, chaque utilisateur dispose de 3 boutons d'action :
- **📱** (Bleu) - Assigner une carte NFC
- **✏️** (Orange) - **Modifier l'utilisateur** ← Cliquez ici
- **🗑️** (Rouge) - Supprimer l'utilisateur

Cliquez sur le bouton **✏️ (orange)** de l'utilisateur que vous souhaitez modifier.

### Étape 2 : Modifier les Informations

Un modal s'ouvre avec les informations actuelles de l'utilisateur pré-remplies :

#### Champs Obligatoires
- **Nom** : Le nom de famille de l'utilisateur
- **Prénom** : Le prénom de l'utilisateur
- **Niveau d'accès** : Le type de personne (ex: "Niveau 1", "Administrateur", "Visiteur")

#### Champs Optionnels
- **Email** : L'adresse email de l'utilisateur
- **Téléphone** : Le numéro de téléphone

#### Information en Lecture Seule
- **💳 Carte actuelle** : Affiche l'UID de la carte NFC assignée (ou "Non assignée")

### Étape 3 : Enregistrer les Modifications

1. Modifiez les champs souhaités
2. Cliquez sur le bouton **"Enregistrer les modifications"** (orange)
3. L'application envoie les modifications à l'API
4. Un message de confirmation s'affiche :
   - ✅ "Nom Prénom modifié(e) avec succès" en cas de succès
   - ❌ Message d'erreur en cas de problème

### Étape 4 : Vérification

- Le modal se ferme automatiquement après une modification réussie
- La liste des utilisateurs se rafraîchit automatiquement
- Les nouvelles informations sont immédiatement visibles dans la liste

## ❌ Annuler les Modifications

Pour annuler sans sauvegarder :
- Cliquez sur le bouton **✕** en haut à droite du modal
- Ou cliquez en dehors du modal (sur le fond sombre)

## ⚠️ Validation et Erreurs

### Validation des Champs

L'application vérifie que :
- Le **Nom** n'est pas vide
- Le **Prénom** n'est pas vide
- Le **Niveau d'accès** n'est pas vide

Si un champ obligatoire est vide, un message d'erreur s'affiche :
> ❌ "Veuillez remplir tous les champs obligatoires"

### Erreurs Possibles

**Erreur d'authentification**
- Message : "Erreur d'authentification"
- Cause : Le token JWT a expiré ou est invalide
- Solution : L'application se reconnecte automatiquement

**Erreur réseau**
- Message : "Erreur réseau"
- Cause : Pas de connexion à l'API
- Solution : Vérifiez votre connexion internet et que l'API est accessible

**Erreur de mise à jour**
- Message : "Échec de la mise à jour de la personne"
- Cause : L'API a rejeté la modification
- Solution : Vérifiez les données saisies et réessayez

## 🔄 Synchronisation avec l'API

### Automatique
- La liste des utilisateurs se rafraîchit automatiquement toutes les **30 secondes**
- Après chaque modification réussie, la liste est immédiatement mise à jour

### Manuelle
- Vous pouvez forcer un rafraîchissement en tirant la liste vers le bas (pull-to-refresh)

## 💡 Conseils d'Utilisation

### Bonnes Pratiques

1. **Vérifiez les informations** avant de sauvegarder
2. **Utilisez des niveaux d'accès cohérents** (ex: "Niveau 1", "Niveau 2", etc.)
3. **Renseignez l'email et le téléphone** pour faciliter le contact
4. **Ne modifiez pas la carte NFC** via ce modal (utilisez le bouton 📱 dédié)

### Cas d'Usage Courants

**Corriger une faute de frappe**
1. Cliquez sur ✏️
2. Corrigez le champ concerné
3. Enregistrez

**Changer le niveau d'accès**
1. Cliquez sur ✏️
2. Modifiez le champ "Niveau d'accès"
3. Enregistrez

**Ajouter des informations de contact**
1. Cliquez sur ✏️
2. Remplissez les champs Email et/ou Téléphone
3. Enregistrez

**Mettre à jour plusieurs informations**
1. Cliquez sur ✏️
2. Modifiez tous les champs nécessaires
3. Enregistrez une seule fois

## 🔍 Recherche d'Utilisateurs

Avant de modifier un utilisateur, vous pouvez le rechercher :
- Utilisez la **barre de recherche** en haut de la liste
- Tapez le nom, prénom ou UID de carte
- La liste se filtre automatiquement en temps réel

## 📊 Suivi des Modifications

### Logs
Toutes les modifications sont enregistrées dans les logs de l'application :
- Timestamp de la modification
- Utilisateur modifié
- Résultat de l'opération (succès/erreur)

### API
Les modifications sont immédiatement synchronisées avec l'API NSC1 :
- Endpoint : `PUT /personnes/{id}`
- Authentification : JWT Bearer Token
- Format : JSON

## 🆘 Dépannage

### Le bouton ✏️ ne répond pas
- Vérifiez que l'application n'est pas en cours de chargement (indicateur IsBusy)
- Redémarrez l'application si nécessaire

### Le modal ne s'ouvre pas
- Vérifiez les logs de l'application
- Assurez-vous que l'utilisateur a un ID valide

### Les modifications ne sont pas sauvegardées
- Vérifiez votre connexion à l'API
- Consultez les logs pour voir les messages d'erreur détaillés
- Vérifiez que tous les champs obligatoires sont remplis

### Les modifications ne s'affichent pas
- Attendez le rafraîchissement automatique (30 secondes)
- Ou forcez un rafraîchissement manuel

## 📞 Support

Pour toute question ou problème :
1. Consultez les logs de l'application
2. Vérifiez ce guide
3. Consultez [MODIFICATION_UTILISATEURS.md](MODIFICATION_UTILISATEURS.md) pour les détails techniques
4. Créez une issue dans le repository du projet

---

**Dernière mise à jour** : 13 octobre 2025  
**Version du guide** : 1.0
