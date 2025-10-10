# 🔍 Logs détaillés ajoutés - Prêt pour le diagnostic

## ✅ Modifications apportées

J'ai ajouté des logs **très détaillés** pour identifier exactement où se situe le problème d'authentification.

### 1. Logs dans `EnsureAuthenticatedAsync()`
Maintenant tu verras :
```
[API] Token absent ou expiré, authentification nécessaire...
[API] Résultat authentification: True/False
```
Ou :
```
[API] Token valide jusqu'à [date/heure]
```

### 2. Logs d'exception détaillés
En cas d'erreur, tu verras :
```
[API] ❌ Exception d'authentification: HttpRequestException
[API] Message: The SSL connection could not be established
[API] InnerException: SocketException
[API] InnerMessage: No connection could be made because the target machine actively refused it
[API] StackTrace: ...
```

### 3. Timeout augmenté
- Avant : 100 secondes (défaut)
- Maintenant : **30 secondes** explicites

### 4. Gestion SSL améliorée
En mode DEBUG, tous les certificats SSL sont acceptés automatiquement.

## 🎯 Ce que tu dois faire MAINTENANT

### Étape 1 : Relance l'application en mode Debug
1. **Ferme l'application** si elle est ouverte
2. Dans Rider, appuie sur **F5** (ou clique sur ▶️ Debug)

### Étape 2 : Ouvre la console
1. Appuie sur **Alt+5** (fenêtre Debug)
2. Clique sur l'onglet **"Console"**

### Étape 3 : Teste la connexion
1. Dans l'app, clique sur **"Gestion"** > **"Utilisateurs"**
2. **Regarde immédiatement la console**

### Étape 4 : Copie TOUS les logs
Tu devrais voir quelque chose comme :

**Scénario 1 : Authentification réussie**
```
[API] Token absent ou expiré, authentification nécessaire...
[API] Tentative d'authentification pour NSC1_API...
[API] URL: https://kasalali.alwaysdata.net/API_NSC1/login
[API] Status Code: OK
[API] Réponse: {"token":"eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9..."}
[API] ✅ Authentification réussie! Token reçu.
[API] Résultat authentification: True
[PersonneService] Récupération de la liste des personnes...
[PersonneService] ✅ 9 personnes récupérées
```

**Scénario 2 : Erreur SSL**
```
[API] Token absent ou expiré, authentification nécessaire...
[API] Tentative d'authentification pour NSC1_API...
[API] URL: https://kasalali.alwaysdata.net/API_NSC1/login
[API] ❌ Exception d'authentification: HttpRequestException
[API] Message: The SSL connection could not be established
[API] InnerException: AuthenticationException
[API] InnerMessage: The remote certificate is invalid
[API] StackTrace: ...
[API] Résultat authentification: False
```

**Scénario 3 : Erreur réseau**
```
[API] Token absent ou expiré, authentification nécessaire...
[API] Tentative d'authentification pour NSC1_API...
[API] URL: https://kasalali.alwaysdata.net/API_NSC1/login
[API] ❌ Exception d'authentification: HttpRequestException
[API] Message: No connection could be made
[API] InnerException: SocketException
[API] InnerMessage: No such host is known
[API] StackTrace: ...
[API] Résultat authentification: False
```

## 📋 Checklist

Avant de me partager les logs :

- [ ] J'ai **fermé** l'application
- [ ] J'ai **relancé** en mode Debug (F5)
- [ ] La fenêtre **Console** est ouverte (Alt+5)
- [ ] J'ai cliqué sur **"Gestion" > "Utilisateurs"**
- [ ] J'ai **copié TOUS** les messages `[API]` et `[PersonneService]`

## 🎯 Que chercher dans les logs

### ✅ Si tu vois "✅ Authentification réussie!"
👍 L'API fonctionne ! Le problème est ailleurs (probablement dans PersonneService).

### ❌ Si tu vois "SSL connection could not be established"
Le certificat SSL pose problème. Vérifie que le code dans `MauiProgram.cs` est bien présent.

### ❌ Si tu vois "No connection could be made"
Problème de réseau. Vérifie ta connexion internet et teste l'URL dans un navigateur.

### ❌ Si tu vois "Status Code: Unauthorized"
Les credentials sont incorrects. Vérifie dans `ApiService.cs` ligne 20-21.

### ❌ Si tu ne vois AUCUN log `[API]`
L'application n'appelle pas l'API. Problème d'injection de dépendances.

## 🚀 Action immédiate

**Relance l'app en mode Debug et partage-moi TOUS les logs `[API]` que tu vois !**

Avec ces logs détaillés, je pourrai identifier le problème exact en quelques secondes. 🔍

---

**Important** : N'oublie pas de copier **TOUS** les messages, même ceux qui semblent répétitifs !
