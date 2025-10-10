# 🐛 Guide de Débogage API

## 📊 Logs ajoutés

J'ai ajouté des logs détaillés dans les services pour diagnostiquer le problème de connexion :

### Logs dans ApiService
- `[API] Tentative d'authentification pour {username}...`
- `[API] URL: {url}`
- `[API] Status Code: {code}`
- `[API] Réponse: {content}`
- `[API] ✅ Authentification réussie!` ou `[API] ❌ Token vide ou null`
- `[API] ❌ Erreur {code}: {message}`
- `[API] ❌ Exception: {type} - {message}`

### Logs dans PersonneService
- `[PersonneService] Récupération de la liste des personnes...`
- `[PersonneService] ✅ {count} personnes récupérées`
- `[PersonneService] ❌ Erreur: {message}`

## 🔍 Comment voir les logs

### Dans Rider
1. Lance l'application en mode Debug (F5)
2. Ouvre la fenêtre **"Debug"** en bas
3. Sélectionne l'onglet **"Console"**
4. Tous les messages `[API]` et `[PersonneService]` s'afficheront ici

### Dans Visual Studio
1. Lance l'application en mode Debug (F5)
2. Ouvre la fenêtre **"Output"** (Affichage > Sortie)
3. Dans le menu déroulant, sélectionne **"Debug"**
4. Les logs s'afficheront ici

## 🧪 Tests manuels de l'API

### Test 1 : Connexion de base
```powershell
Invoke-WebRequest -Uri "http://kasalali.alwaysdata.net/API_NSC1/" -Method GET
```
**Résultat attendu** : Status 200 OK

### Test 2 : Login (à tester depuis un outil comme Postman)
```
POST http://kasalali.alwaysdata.net/API_NSC1/login
Content-Type: application/json

{
  "username": "NSC1_API",
  "password": "Jone_Porte!87-/"
}
```
**Résultat attendu** : `{"token": "eyJ..."}`

### Test 3 : Récupération des personnes (avec token)
```
GET http://kasalali.alwaysdata.net/API_NSC1/personnes
Authorization: Bearer {votre_token}
```

## 🔧 Problèmes possibles et solutions

### Problème 1 : Erreur 405 (Méthode non autorisée)
**Cause** : L'endpoint `/login` n'accepte peut-être pas POST ou nécessite une configuration spéciale

**Solution** :
1. Vérifie les logs pour voir l'URL exacte appelée
2. L'API PHP utilise peut-être un format différent
3. Vérifie que le fichier `routesJWT.php` est bien chargé

### Problème 2 : Erreur de réseau / Timeout
**Cause** : Problème de connexion internet ou firewall

**Solution** :
1. Vérifie ta connexion internet
2. Teste l'URL dans un navigateur : http://kasalali.alwaysdata.net/API_NSC1/
3. Désactive temporairement le firewall/antivirus

### Problème 3 : Token null ou vide
**Cause** : La réponse de l'API n'est pas au format attendu

**Solution** :
1. Regarde les logs `[API] Réponse: {content}`
2. Vérifie que la réponse contient bien `{"token": "..."}`
3. Le format pourrait être différent (ex: `{"jwt": "..."}`)

### Problème 4 : CORS / Certificat SSL
**Cause** : Problème de certificat ou CORS

**Solution** :
1. L'API est en HTTP (pas HTTPS), donc pas de problème SSL normalement
2. CORS ne devrait pas affecter une application native MAUI

## 📝 Checklist de débogage

Quand tu lances l'app, vérifie dans les logs :

- [ ] `[API] Test de connexion à http://kasalali.alwaysdata.net/API_NSC1/`
- [ ] `[API] Connexion test: 200` (ou autre code)
- [ ] `[API] Tentative d'authentification pour NSC1_API...`
- [ ] `[API] URL: http://kasalali.alwaysdata.net/API_NSC1/login`
- [ ] `[API] Status Code: ???` (note le code)
- [ ] `[API] Réponse: ???` (note le contenu)

## 🎯 Prochaines étapes selon les logs

### Si tu vois "Status Code: 200"
✅ L'authentification fonctionne !
- Vérifie si le token est extrait correctement
- Regarde le contenu de la réponse

### Si tu vois "Status Code: 404"
❌ L'endpoint n'existe pas
- L'URL est peut-être incorrecte
- Vérifie que l'API est bien déployée

### Si tu vois "Status Code: 405"
❌ Méthode non autorisée
- L'API n'accepte peut-être pas POST sur `/login`
- Vérifie la configuration du serveur PHP

### Si tu vois "Status Code: 401"
❌ Credentials incorrects
- Vérifie username/password
- Regarde le message d'erreur dans la réponse

### Si tu vois une exception réseau
❌ Problème de connexion
- Vérifie ta connexion internet
- Teste l'URL dans un navigateur
- Vérifie le firewall

## 🔄 Modifications apportées

### ApiService.cs
- ✅ Changé `/login` en `login` (sans slash initial)
- ✅ Changé `/` en `""` pour le test de connexion
- ✅ Ajout de logs détaillés partout
- ✅ Affichage du contenu de la réponse

### PersonneService.cs
- ✅ Changé `/personnes` en `personnes` (sans slash initial)
- ✅ Ajout de logs détaillés

## 📞 Que faire maintenant ?

1. **Lance l'application en mode Debug**
2. **Copie tous les logs qui commencent par `[API]` ou `[PersonneService]`**
3. **Partage-les avec moi** pour qu'on puisse identifier le problème exact

### Format attendu des logs :
```
[API] Test de connexion à http://kasalali.alwaysdata.net/API_NSC1/
[API] Connexion test: 200
[API] Tentative d'authentification pour NSC1_API...
[API] URL: http://kasalali.alwaysdata.net/API_NSC1/login
[API] Status Code: 405
[API] ❌ Erreur 405: Method Not Allowed
```

## 🛠️ Test rapide avec Postman

Si tu as Postman installé, teste rapidement :

1. **Nouvelle requête POST**
   - URL : `http://kasalali.alwaysdata.net/API_NSC1/login`
   - Headers : `Content-Type: application/json`
   - Body (raw JSON) :
     ```json
     {
       "username": "NSC1_API",
       "password": "Jone_Porte!87-/"
     }
     ```

2. **Clique sur Send**

3. **Note la réponse** :
   - Status code : ???
   - Body : ???

Cela nous dira si le problème vient de l'API ou de l'application.

---

**N'oublie pas** : Lance l'app en mode Debug et partage les logs `[API]` ! 🔍
