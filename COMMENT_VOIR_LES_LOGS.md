# 🔍 Comment voir les logs de débogage

## 📊 Modifications apportées

J'ai ajouté des améliorations pour résoudre le problème :

### 1. Correction de la désérialisation JSON
- ✅ Le contenu n'est plus lu deux fois
- ✅ Utilisation de `JsonSerializer.Deserialize` avec le contenu déjà lu

### 2. Gestion des certificats SSL
- ✅ En mode DEBUG, les certificats SSL sont acceptés automatiquement
- ✅ Cela évite les erreurs de certificat auto-signé

### 3. Logs détaillés
Tous les appels API affichent maintenant :
- L'URL appelée
- Le status code de la réponse
- Le contenu de la réponse
- Les erreurs détaillées

## 🔍 Comment voir les logs dans Rider

### Méthode 1 : Fenêtre Debug (Recommandé)

1. **Lance l'application en mode Debug**
   - Appuie sur `F5` ou clique sur le bouton ▶️ Debug
   
2. **Ouvre la fenêtre Debug**
   - Menu : `View` > `Tool Windows` > `Debug`
   - Ou appuie sur `Alt+5`

3. **Sélectionne l'onglet "Console"**
   - En bas de la fenêtre Debug, tu verras plusieurs onglets
   - Clique sur **"Console"**

4. **Cherche les messages `[API]`**
   - Tous les logs de l'API commencent par `[API]`
   - Exemple : `[API] Tentative d'authentification pour NSC1_API...`

### Méthode 2 : Output Window

1. **Ouvre la fenêtre Output**
   - Menu : `View` > `Tool Windows` > `Output`
   - Ou appuie sur `Alt+2`

2. **Filtre par "Debug"**
   - Dans le menu déroulant en haut, sélectionne **"Debug"**

3. **Cherche les messages `[API]`**

## 📝 Messages à surveiller

### ✅ Authentification réussie
```
[API] Tentative d'authentification pour NSC1_API...
[API] URL: https://kasalali.alwaysdata.net/API_NSC1/login
[API] Status Code: OK
[API] Réponse: {"token":"eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9..."}
[API] ✅ Authentification réussie! Token reçu.
```

### ❌ Erreur d'authentification
```
[API] Tentative d'authentification pour NSC1_API...
[API] URL: https://kasalali.alwaysdata.net/API_NSC1/login
[API] Status Code: Unauthorized
[API] ❌ Erreur 401: Invalid credentials
```

### ❌ Erreur de connexion
```
[API] Tentative d'authentification pour NSC1_API...
[API] ❌ Exception d'authentification: HttpRequestException
[API] Message: The SSL connection could not be established
```

### ❌ Erreur de certificat SSL
```
[API] ❌ Exception d'authentification: HttpRequestException
[API] Message: The remote certificate is invalid
```

## 🎯 Que faire selon les logs

### Si tu vois "✅ Authentification réussie"
👍 **L'API fonctionne !** Le problème est ailleurs.
- Vérifie les logs `[PersonneService]`
- Vérifie que les données s'affichent

### Si tu vois "Status Code: Unauthorized"
❌ **Credentials incorrects**
- Vérifie username/password dans `ApiService.cs`
- Devrait être : `NSC1_API` / `Jone_Porte!87-/`

### Si tu vois "SSL connection could not be established"
❌ **Problème de certificat SSL**
- Vérifie que le code dans `MauiProgram.cs` est bien présent
- Le handler SSL devrait accepter tous les certificats en DEBUG

### Si tu vois "Exception: SocketException"
❌ **Problème de connexion réseau**
- Vérifie ta connexion internet
- Teste l'URL dans un navigateur : https://kasalali.alwaysdata.net/API_NSC1/

### Si tu ne vois AUCUN log `[API]`
❌ **L'application n'appelle pas l'API**
- Vérifie que tu as bien cliqué sur "Gestion" > "Utilisateurs"
- Vérifie que l'injection de dépendances fonctionne

## 🛠️ Actions de débogage

### Action 1 : Vérifier les logs
1. Lance l'app en mode Debug (F5)
2. Clique sur "Gestion" > "Utilisateurs"
3. Regarde la fenêtre Console
4. **Copie TOUS les messages qui commencent par `[API]` ou `[PersonneService]`**
5. Partage-les avec moi

### Action 2 : Tester manuellement l'API
```bash
# Exécute ce script PowerShell
.\test_api.ps1
```
Si ce script fonctionne mais pas l'application, c'est un problème de configuration MAUI.

### Action 3 : Vérifier la compilation
```bash
dotnet clean
dotnet build
```
Assure-toi qu'il n'y a **0 erreur**.

## 📋 Checklist de diagnostic

Avant de me partager les logs, vérifie :

- [ ] L'application est lancée en mode **Debug** (F5)
- [ ] Tu as cliqué sur **"Gestion" > "Utilisateurs"**
- [ ] La fenêtre **Console** est ouverte (Alt+5)
- [ ] Tu vois des messages dans la console
- [ ] Tu as copié **TOUS** les messages `[API]` et `[PersonneService]`

## 🎬 Prochaines étapes

1. **Lance l'application en mode Debug**
2. **Clique sur "Gestion" > "Utilisateurs"**
3. **Copie les logs de la console**
4. **Partage-les avec moi**

Je pourrai alors identifier exactement où se situe le problème !

---

**Astuce** : Tu peux aussi filtrer les logs en tapant `[API]` dans la barre de recherche de la console. 🔍
