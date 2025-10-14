# Corrections du 14 octobre 2025

## ⚠️ PROBLÈME CRITIQUE DÉCOUVERT

### ❌ L'API ne supporte pas la mise à jour des utilisateurs

**Diagnostic:** L'API NSC1 retourne une erreur **405 Method Not Allowed** pour les requêtes PUT.

**Logs de débogage:**
```
[API] PUT Response Status: MethodNotAllowed
[API] PUT Error Content: {
    "statusCode": 405,
    "error": {
        "type": "NOT_ALLOWED",
        "description": "Method not allowed. Must be one of: OPTIONS, GET, DELETE"
    }
}
```

**Endpoints disponibles sur l'API:**
- ✅ `GET /personnes` - Liste
- ✅ `GET /personnes/{id}` - Récupère
- ✅ `POST /personnes` - Crée
- ✅ `DELETE /personnes/{id}` - Supprime
- ❌ `PUT /personnes/{id}` - **NON SUPPORTÉ**
- ❌ `PATCH /personnes/{id}` - **NON SUPPORTÉ**

### Solutions possibles

1. **[RECOMMANDÉ] Contacter le développeur de l'API** pour ajouter un endpoint PUT ou PATCH
2. **Workaround temporaire:** Implémenter DELETE + POST (⚠️ perte d'ID, effets de bord possibles)
3. **Désactiver la fonctionnalité** de modification en attendant une mise à jour de l'API

---

## Problèmes résolus

### 1. ✅ Échec de mise à jour d'utilisateur
**Fichiers:** 
- `Services\PersonneService.cs`
- `Services\ApiService.cs`

**Problème:** Incohérence dans le format des endpoints (certains avec `/`, d'autres sans)

**Solution:** 
1. **Standardisation des endpoints** - Tous les endpoints utilisent maintenant le format sans slash initial pour être cohérents avec la BaseUrl:
   - `personnes` (liste)
   - `personnes/{id}` (GET/PUT/DELETE)
   
2. **Logs détaillés ajoutés** dans `ApiService.PutAsync()`:
   - URL de la requête
   - Code de statut HTTP
   - Contenu de l'erreur si échec

```csharp
// Standardisation appliquée
GetAsync<List<PersonneDto>>("personnes")           // ✅
PostAsync("personnes", createDto)                   // ✅
PutAsync($"personnes/{id}", updateDto)              // ✅
DeleteAsync($"personnes/{id}")                      // ✅
GetAsync<PersonneDto>($"personnes/{id}")           // ✅
```

---

### 2. ✅ Popup "Données synchronisées" multiple
**Fichier:** `ViewModels\UsersViewModel.cs`

**Problème:** Le toast de succès s'affichait à chaque rafraîchissement automatique (toutes les 30 secondes)

**Solution:** Ajout d'un paramètre optionnel `showSuccessToast` à la méthode `LoadUsersFromApi()` pour afficher le toast uniquement lors d'un rafraîchissement manuel.

---

### 3. ✅ Logs invisibles (texte noir sur fond noir)
**Fichier:** `Views\LogsPage.xaml` (ligne 39)

**Problème:** Le texte des logs était noir sur fond noir

**Solution:** Changement de la couleur du texte de `Black` à `White`

```xml
<Label x:Name="LogsLabel"
       FontFamily="Courier New"
       FontSize="12"
       TextColor="White"/>
```

## Test et Débogage

### Procédure de test
1. **Lancer l'application** et aller dans l'onglet Gestion
2. **Cliquer sur "Modifier"** sur un utilisateur existant
3. **Modifier** le nom ou prénom
4. **Cliquer sur "Enregistrer"**
5. **Consulter la page Logs** pour voir les détails de la requête:
   - URL exacte appelée
   - Code de statut HTTP reçu
   - Contenu de l'erreur si échec

### Si le problème persiste
**Vérifiez dans les logs:**
- `[API] PUT Request to: personnes/{id}` → URL correcte
- `[API] PUT Response Status: {code}` → Devrait être 200 ou 204
- `[API] PUT Error Content:` → Détails de l'erreur API

**Causes possibles:**
1. **Problème d'authentification** → Vérifier le token JWT
2. **Format de données incorrect** → Vérifier que tous les champs requis sont présents
3. **ID utilisateur invalide** → Vérifier que l'ID existe dans la base
4. **Droits insuffisants** → Vérifier les permissions de l'utilisateur API
