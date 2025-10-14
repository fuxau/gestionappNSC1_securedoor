# Intégration MQTT

Ce projet intègre la publication automatique des UIDs RFID via MQTT.

## Configuration MQTT

- **Broker**: 172.31.254.110
- **Port**: 1883
- **Topic**: rfid/access
- **Format du payload**: `BADGE:<UID>` (sans espace)
- **Connexion**: Automatique au démarrage de l'application

## Fonctionnalités

### Connexion automatique
Le service MQTT se connecte automatiquement au broker au démarrage de l'application. Aucune action manuelle n'est nécessaire.

### Publication automatique
Chaque fois qu'une carte RFID est lue avec succès, son UID est automatiquement publié sur le topic MQTT `rfid/access`.

### Service MQTT
Le service `MqttService` gère la connexion au broker MQTT et la publication des messages.

**Méthodes principales:**
- `ConnectAsync(string brokerAddress, int port, string clientId)` - Connexion au broker (appelée automatiquement)
- `PublishAsync(string topic, string message)` - Publication d'un message
- `PublishRfidAccessAsync(string cardUid)` - Publication d'un UID RFID sur le topic rfid/access
- `DisconnectAsync()` - Déconnexion du broker

### Intégration RFID
Le service `RfidService` a été mis à jour pour:
1. Publier automatiquement chaque UID lu sur MQTT
2. Maintenir la détection automatique des cartes (polling)
3. Déclencher les événements `CardDetected` pour les autres composants
4. Utiliser le format exact `BADGE:<UID>` sans espace

### Utilisation avec le lecteur RFID

```csharp
// Injection du service RFID (qui inclut déjà MQTT)
IRfidService rfidService;

// Le service MQTT se connecte automatiquement au démarrage
// Aucune connexion manuelle n'est nécessaire

// Connexion au lecteur
bool connected = rfidService.Connect(6, 19200);

if (connected)
{
    // Lecture d'une carte (publie automatiquement sur MQTT avec le format BADGE:<UID>)
    var result = await rfidService.ReadCardAsync();
    
    if (result.Success)
    {
        Console.WriteLine($"Carte lue et publiée: {result.CardId}");
        // Message MQTT envoyé: BADGE:<CardId>
    }
}

// Déconnexion
rfidService.Disconnect();
```

## Logs de débogage

Le service MQTT écrit des logs dans la console de débogage:

```
[MqttService] Connexion à 172.31.254.110:1883...
[MqttService] Résultat connexion: Success
[MqttService] Publication sur rfid/access: BADGE:ABC123
[MqttService] Résultat publication: Success
[RfidService] UID publié sur MQTT: ABC123
```

## Connexion automatique au démarrage

Le service MQTT se connecte automatiquement au broker `172.31.254.110:1883` environ 1 seconde après le démarrage de l'application. Cette connexion est maintenue active pour toute la durée de vie de l'application.

## Gestion des erreurs

Le service MQTT tente automatiquement de se reconnecter si la connexion échoue lors d'une publication. Les erreurs sont loggées mais n'interrompent pas le flux de lecture RFID.

## Tests

Pour tester l'intégration MQTT sans lecteur RFID physique:

```csharp
IMqttService mqttService = new MqttService();
// La connexion se fait automatiquement, attendre 1-2 secondes
await Task.Delay(2000);
await mqttService.PublishRfidAccessAsync("TEST123456");
// Message envoyé: BADGE:TEST123456
```

Vous pouvez utiliser un client MQTT comme MQTT Explorer pour vérifier la réception des messages sur le topic `rfid/access`. Le message reçu aura le format exact : `BADGE:<UID>` sans espace après les deux-points.
