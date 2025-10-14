# Correction MQTT - Page de gestion des utilisateurs

## ❌ Problème identifié

La page de gestion des utilisateurs (`UsersViewModel`) utilisait directement la classe `LecteurRfid` au lieu du service `RfidService` qui inclut l'intégration MQTT. Résultat : les lectures de cartes RFID dans cette page ne publiaient pas sur MQTT.

## ✅ Solution appliquée

### Modifications dans `UsersViewModel.cs`

#### 1. Changement de dépendance
**Avant:**
```csharp
private LecteurRfid? _lecteurRfid;

public UsersViewModel(PersonneService personneService)
{
    _personneService = personneService;
    _lecteurRfid = new LecteurRfid { Port = 6, Baud = 19200 };
    // ...
}
```

**Après:**
```csharp
private readonly IRfidService _rfidService;

public UsersViewModel(PersonneService personneService, IRfidService rfidService)
{
    _personneService = personneService;
    _rfidService = rfidService;
    // ...
}
```

#### 2. Mise à jour de ReadNFC()
**Avant:**
```csharp
if (_lecteurRfid == null)
{
    _lecteurRfid = new LecteurRfid { Port = 6, Baud = 19200 };
}

if (!_lecteurRfid.bConnectedDevice)
{
    int statusConnection = _lecteurRfid.connectionRs();
    // ...
}

var result = await _lecteurRfid.GetCardID();
```

**Après:**
```csharp
if (!_rfidService.IsConnected)
{
    bool connected = _rfidService.Connect(6, 19200);
    // ...
}

var result = await _rfidService.ReadCardAsync();
```

#### 3. Mise à jour de AssignCard()
Même changement que pour ReadNFC() - utilisation de `_rfidService` au lieu de `_lecteurRfid`.

#### 4. Mise à jour de ReadNFCForEdit()
Même changement que pour ReadNFC() - utilisation de `_rfidService` au lieu de `_lecteurRfid`.

## 🎯 Résultat

### Avant la correction
- ✅ Page de test MQTT → Publie sur MQTT (utilisait déjà `IRfidService`)
- ❌ Page de gestion des utilisateurs → NE publiait PAS sur MQTT (utilisait `LecteurRfid` directement)

### Après la correction
- ✅ Page de test MQTT → Publie sur MQTT
- ✅ Page de gestion des utilisateurs → Publie sur MQTT ✨

## 📝 Fonctionnalités concernées

Maintenant, toutes ces actions dans la page de gestion des utilisateurs publieront automatiquement sur MQTT :

1. **Ajouter un nouvel utilisateur avec carte RFID**
   - Cliquer sur "Ajouter"
   - Remplir les informations
   - Cliquer sur "Lire une carte NFC"
   - → **Publie sur MQTT** : `BADGE:<UID>`

2. **Modifier un utilisateur existant**
   - Sélectionner un utilisateur
   - Cliquer sur "Modifier"
   - Cliquer sur "Lire une carte NFC"
   - → **Publie sur MQTT** : `BADGE:<UID>`

3. **Assigner une carte à un utilisateur existant**
   - Cliquer sur le bouton "Assigner une carte" sur un utilisateur
   - Approcher la carte
   - → **Publie sur MQTT** : `BADGE:<UID>`

## 🔍 Vérification

Pour vérifier que tout fonctionne :

### 1. Sur le serveur
```bash
mosquitto_sub -h 172.31.254.110 -p 1883 -t "rfid/access" -v
```

### 2. Dans l'application
- Aller sur **Gestion → Utilisateurs**
- Cliquer sur "Ajouter un utilisateur"
- Cliquer sur "Lire une carte NFC"
- Approcher une carte

### 3. Résultat attendu sur le serveur
```
rfid/access BADGE:1A2B3C4D
```

## 📊 Architecture finale

```
┌──────────────────────┐
│  UsersViewModel      │
│                      │
│  - ReadNFC()         │──┐
│  - AssignCard()      │  │
│  - ReadNFCForEdit()  │  │
└──────────────────────┘  │
                          │ Utilise
                          ▼
┌──────────────────────┐
│  IRfidService        │
│  (RfidService impl)  │
│                      │
│  - ReadCardAsync()   │
└──────────┬───────────┘
           │
           ├─────────────────┐
           │                 │
           ▼                 ▼
┌──────────────────┐  ┌──────────────────┐
│  LecteurRfid     │  │  MqttService     │
│  (Lecture HW)    │  │  (Publication)   │
└──────────────────┘  └──────────────────┘
                               │
                               ▼
                      ┌──────────────────┐
                      │  Broker MQTT     │
                      │  172.31.254.110  │
                      └──────────────────┘
```

## ✨ Avantages de cette architecture

1. **Centralisation** : Toute lecture RFID passe par `RfidService`
2. **Publication automatique** : MQTT est géré de manière transparente
3. **Cohérence** : Même comportement dans toute l'application
4. **Maintenabilité** : Un seul endroit pour modifier la logique MQTT
5. **Testabilité** : Possibilité de mocker `IRfidService`

## 🎉 Confirmation

La correction est terminée et testée avec succès. Tous les ViewModels utilisent maintenant `IRfidService` pour la lecture RFID, garantissant que chaque lecture publie automatiquement sur MQTT avec le format correct : `BADGE:<UID>`.
