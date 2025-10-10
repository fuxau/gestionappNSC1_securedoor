# 🔴 Problème de Connexion API - Diagnostic et Solutions

## 📊 Diagnostic du problème

### Résultats des tests

✅ **Test 1 : Connexion de base** - RÉUSSI
- URL : `http://kasalali.alwaysdata.net/API_NSC1/`
- Status : 200 OK
- L'API répond correctement

❌ **Test 2 : Authentification** - ÉCHEC
- URL : `http://kasalali.alwaysdata.net/API_NSC1/login`
- Status : 405 Method Not Allowed
- Message : "Method not allowed. Must be one of: POST, OPTIONS"

### Cause identifiée

L'API retourne une erreur **405 (Méthode non autorisée)** alors que le message indique que POST est autorisé. Cela suggère plusieurs possibilités :

1. **L'endpoint `/login` n'est pas correctement déployé** sur le serveur
2. **Configuration CORS incorrecte** nécessitant une requête OPTIONS préalable
3. **Problème de routage** dans Slim Framework
4. **L'API n'est pas complètement déployée** (fichier `routesJWT.php` manquant)

## 🔍 Analyse technique

### Code PHP attendu (routesJWT.php)
```php
$app->post('/login', function (Request $request, Response $response) {
    $params = (array)$request->getParsedBody();
    $username = $params['username'];
    $password = $params['password'];

    if ($username === 'NSC1_API' && $password === 'Jone_Porte!87-/') {
        $userData = ['id' => 1, 'username' => $username];
        $token = JwtHelper::generateToken($userData);
        $response->getBody()->write(json_encode(['token' => $token]));
        return $response->withHeader('Content-Type', 'application/json');
    }
    
    $response->getBody()->write(json_encode(['error' => 'Invalid credentials']));
    return $response->withStatus(401)->withHeader('Content-Type', 'application/json');
});
```

### Réponse actuelle du serveur
```json
{
    "statusCode": 405,
    "error": {
        "type": "NOT_ALLOWED",
        "description": "Method not allowed. Must be one of: POST, OPTIONS"
    }
}
```

## 💡 Solutions possibles

### Solution 1 : Vérifier le déploiement de l'API ⭐ RECOMMANDÉ

**Actions à faire :**

1. **Vérifier que tous les fichiers sont déployés** sur alwaysdata.net
   - `app/routes.php`
   - `src/routes/routesJWT.php`
   - `src/Middleware/JwtHelper.php`
   - `src/Middleware/JwtMiddleware.php`

2. **Vérifier le fichier `.htaccess`** (si Apache)
   ```apache
   RewriteEngine On
   RewriteCond %{REQUEST_FILENAME} !-f
   RewriteCond %{REQUEST_FILENAME} !-d
   RewriteRule ^ index.php [QSA,L]
   ```

3. **Vérifier le point d'entrée** (`public/index.php`)
   - Doit charger `app/routes.php`
   - Doit inclure les routes JWT

4. **Tester directement sur le serveur**
   - Se connecter en SSH ou via le panel alwaysdata
   - Vérifier les logs d'erreur PHP
   - Vérifier que Composer a installé les dépendances

### Solution 2 : Utiliser le mode DÉMO temporairement

En attendant de résoudre le problème API, tu peux utiliser un service mock pour tester l'application.

**Dans `MauiProgram.cs`, remplace :**
```csharp
// Configuration actuelle (ne fonctionne pas)
builder.Services.AddHttpClient<IApiService, ApiService>();
```

**Par :**
```csharp
// Mode DÉMO (pour tester l'application)
builder.Services.AddSingleton<IApiService, MockApiService>();
```

**Avantages :**
- ✅ L'application fonctionne immédiatement
- ✅ Tu peux tester toute l'interface
- ✅ Les données de démonstration s'affichent
- ⚠️ Aucune donnée réelle n'est sauvegardée

**Inconvénients :**
- ❌ Pas de connexion réelle à l'API
- ❌ Pas de sauvegarde des données

### Solution 3 : Modifier l'URL de l'API

Il est possible que l'API soit déployée à un autre endroit.

**Essayer ces URLs alternatives :**
```
http://kasalali.alwaysdata.net/login
http://kasalali.alwaysdata.net/api/login
http://kasalali.alwaysdata.net/API_NSC1/public/login
```

**Dans `ApiService.cs`, ligne 19, modifier :**
```csharp
private const string BaseUrl = "http://kasalali.alwaysdata.net/API_NSC1";
```

### Solution 4 : Ajouter un handler CORS OPTIONS

Le serveur attend peut-être une requête OPTIONS en premier.

**Modifier `ApiService.cs` pour ajouter :**
```csharp
public async Task<bool> AuthenticateAsync(string username, string password)
{
    try
    {
        // Envoyer OPTIONS d'abord (CORS preflight)
        await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Options, "login"));
        
        // Puis POST
        var loginData = new { username = username, password = password };
        var response = await _httpClient.PostAsJsonAsync("login", loginData);
        // ...
    }
    catch (Exception ex)
    {
        // ...
    }
}
```

## 🎯 Plan d'action recommandé

### Étape 1 : Mode DÉMO (Immédiat)
1. Active le `MockApiService` dans `MauiProgram.cs`
2. Lance l'application
3. Vérifie que tout fonctionne visuellement
4. **Temps estimé : 2 minutes**

### Étape 2 : Diagnostic API (Court terme)
1. Connecte-toi au panel alwaysdata.net
2. Vérifie que tous les fichiers PHP sont présents
3. Consulte les logs d'erreur PHP
4. Vérifie la configuration Apache/Nginx
5. **Temps estimé : 15-30 minutes**

### Étape 3 : Correction API (Moyen terme)
1. Redéploie l'API si nécessaire
2. Teste avec Postman ou curl
3. Une fois que `/login` fonctionne, reviens à `ApiService`
4. **Temps estimé : 1-2 heures**

## 🛠️ Commandes utiles

### Tester l'API avec curl (si disponible)
```bash
curl -X POST http://kasalali.alwaysdata.net/API_NSC1/login \
  -H "Content-Type: application/json" \
  -d '{"username":"NSC1_API","password":"Jone_Porte!87-/"}'
```

### Tester avec PowerShell
```powershell
# Exécute le script de test
.\test_api.ps1
```

### Activer le mode DÉMO
```csharp
// Dans MauiProgram.cs, ligne 22
// Remplace :
builder.Services.AddHttpClient<IApiService, ApiService>();

// Par :
builder.Services.AddSingleton<IApiService, MockApiService>();
```

## 📝 Checklist de vérification API

Sur le serveur alwaysdata.net, vérifie :

- [ ] Le fichier `public/index.php` existe
- [ ] Le fichier `app/routes.php` existe
- [ ] Le fichier `src/routes/routesJWT.php` existe
- [ ] Le fichier `src/Middleware/JwtHelper.php` existe
- [ ] Le fichier `src/Middleware/JwtMiddleware.php` existe
- [ ] Le fichier `composer.json` existe
- [ ] Les dépendances Composer sont installées (`vendor/` existe)
- [ ] Le fichier `.htaccess` est configuré correctement
- [ ] Les logs PHP ne montrent pas d'erreur
- [ ] La version PHP est compatible (7.4+)

## 🔄 Prochaines étapes

### Option A : Mode DÉMO (Rapide)
1. Modifie `MauiProgram.cs` pour utiliser `MockApiService`
2. Lance l'application
3. Teste toutes les fonctionnalités
4. Continue le développement

### Option B : Déboguer l'API (Complet)
1. Accède au serveur alwaysdata.net
2. Vérifie les fichiers et logs
3. Corrige le problème
4. Teste avec Postman
5. Reviens à `ApiService` dans l'application

## 📞 Besoin d'aide ?

Si tu veux que je t'aide à :
- ✅ Activer le mode DÉMO
- ✅ Déboguer l'API sur le serveur
- ✅ Tester d'autres solutions

Partage-moi :
1. Les logs de l'application (fenêtre Debug dans Rider)
2. L'accès au panel alwaysdata (si possible)
3. Les logs d'erreur PHP du serveur

---

**Recommandation** : Commence par le **mode DÉMO** pour vérifier que l'application fonctionne, puis concentre-toi sur la correction de l'API. 🚀
