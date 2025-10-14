# Guide de Dépannage MQTT

## 🔍 Problème: Aucun message reçu sur le serveur

### Étape 1: Vérifier la connexion réseau

1. **Ping du broker MQTT**
   ```bash
   ping 172.31.254.110
   ```
   - Si le ping échoue → Problème réseau
   - Si le ping réussit → Passer à l'étape suivante

2. **Tester le port MQTT**
   ```bash
   telnet 172.31.254.110 1883
   ```
   Ou avec PowerShell:
   ```powershell
   Test-NetConnection -ComputerName 172.31.254.110 -Port 1883
   ```
   - Si la connexion échoue → Vérifier le firewall
   - Si la connexion réussit → Le broker est accessible

### Étape 2: Utiliser la page de test MQTT

1. Lancer l'application
2. Aller sur **Menu → Débogage → Test MQTT**
3. Vérifier la configuration:
   - Broker: `172.31.254.110`
   - Port: `1883`
   - Client ID: `MAUITestClient`
4. Cliquer sur **Connecter**
5. Vérifier les logs en bas de la page

#### Logs attendus lors de la connexion:
```
[HH:mm:ss.fff] Tentative de connexion à 172.31.254.110:1883...
[HH:mm:ss.fff] ✅ Connexion réussie!
[HH:mm:ss.fff] Événement: Statut connexion changé - Connecté
```

6. Cliquer sur **Publier un UID RFID de test**
7. Vérifier les logs:

#### Logs attendus lors de la publication:
```
[HH:mm:ss.fff] Publication RFID UID: ABC12345
[HH:mm:ss.fff] ✅ UID RFID publié avec succès
```

### Étape 2.1: Vérifier la connexion automatique

Au démarrage de l'application, vous devriez voir ces logs dans la console de débogage:
```
[MqttService] Connexion à 172.31.254.110:1883...
[MqttService] Résultat connexion: Success
[MqttService] Événement: Connecté au broker
```

Si ces logs n'apparaissent pas:
1. Vérifier que le broker est accessible
2. Vérifier le firewall
3. Vérifier les logs d'erreur dans Output Window

### Étape 3: Écouter les messages sur le serveur

#### Option A: Mosquitto Client (Linux/Mac)
```bash
mosquitto_sub -h 172.31.254.110 -p 1883 -t "rfid/access" -v
```

#### Option B: MQTT Explorer (Windows/Mac/Linux)
1. Télécharger MQTT Explorer: https://mqtt-explorer.com/
2. Configurer la connexion:
   - Host: `172.31.254.110`
   - Port: `1883`
3. Se connecter
4. S'abonner au topic `rfid/access`

#### Option C: Node-RED (Si installé)
```javascript
[
    {
        "id": "mqtt-listener",
        "type": "mqtt in",
        "topic": "rfid/access",
        "broker": "172.31.254.110:1883",
        "name": "RFID Listener"
    }
]
```

### Étape 4: Vérifier le format du message

Le message publié doit avoir le format exact:
```
Topic: rfid/access
Payload: BADGE:<UID>
```

⚠️ **Important**: Il n'y a **AUCUN ESPACE** après les deux-points.

Exemple correct:
```
Topic: rfid/access
Payload: BADGE:ABC12345
```

Exemple incorrect (avec espace):
```
Topic: rfid/access
Payload: BADGE : ABC12345  ❌
```

### Étape 5: Problèmes courants et solutions

#### ❌ Erreur: "Échec de la connexion"
**Causes possibles:**
- Le broker n'est pas accessible
- Firewall bloque le port 1883
- Adresse IP incorrecte

**Solutions:**
1. Vérifier que le broker MQTT est démarré
2. Vérifier les règles du firewall:
   ```bash
   # Windows Firewall
   netsh advfirewall firewall add rule name="MQTT" dir=in action=allow protocol=TCP localport=1883
   ```
3. Vérifier l'adresse IP du broker

#### ❌ Erreur: "Non connecté, tentative de connexion..."
**Causes possibles:**
- La connexion a été perdue
- Le service tente de se reconnecter automatiquement

**Solutions:**
- Attendre la reconnexion automatique
- Ou cliquer manuellement sur "Connecter" dans la page de test

#### ❌ Erreur: "Échec de la publication"
**Causes possibles:**
- Connexion perdue après la publication
- QoS trop élevé

**Solutions:**
1. Vérifier la connexion
2. Le service utilise QoS 1 (AtLeastOnce) par défaut

#### ⚠️ Avertissement: Messages reçus dans les logs mais pas sur le serveur
**Causes possibles:**
- Le serveur écoute sur le mauvais topic
- Le serveur n'est pas connecté au même broker

**Solutions:**
1. Vérifier que le serveur écoute sur `rfid/access`
2. Vérifier que le serveur utilise le broker `172.31.254.110:1883`
3. Utiliser MQTT Explorer pour voir tous les topics publiés

### Étape 6: Activer les logs détaillés

#### Dans Visual Studio (Debug Output)
1. Ouvrir **View → Output**
2. Sélectionner "Debug" dans le dropdown
3. Chercher les logs commençant par `[MqttService]` ou `[RfidService]`

#### Logs MQTT attendus:
```
[MqttService] Connexion à 172.31.254.110:1883...
[MqttService] Résultat connexion: Success
[MqttService] Événement: Connecté au broker
[MqttService] Publication sur rfid/access: BADGE : ABC123
[MqttService] Résultat publication: Success
[RfidService] UID publié sur MQTT: ABC123
```

### Étape 7: Test avec un client MQTT simple

Créer un fichier Python pour tester:

```python
import paho.mqtt.client as mqtt

def on_connect(client, userdata, flags, rc):
    print(f"Connecté avec le code: {rc}")
    client.subscribe("rfid/access")

def on_message(client, userdata, msg):
    print(f"Message reçu sur {msg.topic}: {msg.payload.decode()}")

client = mqtt.Client()
client.on_connect = on_connect
client.on_message = on_message

client.connect("172.31.254.110", 1883, 60)
client.loop_forever()
```

### Étape 8: Vérifier la configuration du broker MQTT

Si vous avez accès au serveur broker:

#### Mosquitto
Vérifier le fichier de configuration `/etc/mosquitto/mosquitto.conf`:
```
listener 1883
allow_anonymous true
```

Redémarrer le service:
```bash
sudo systemctl restart mosquitto
sudo systemctl status mosquitto
```

#### Vérifier les logs du broker:
```bash
sudo tail -f /var/log/mosquitto/mosquitto.log
```

### Checklist finale

- [ ] Le broker MQTT est démarré et accessible
- [ ] Le port 1883 est ouvert dans le firewall
- [ ] L'application se connecte avec succès (voir page de test)
- [ ] La publication réussit (voir logs)
- [ ] Un client MQTT externe peut se connecter au broker
- [ ] Le client externe peut s'abonner au topic `rfid/access`
- [ ] Le format du message est correct: `BADGE : <UID>`

## 📞 Besoin d'aide supplémentaire?

Si le problème persiste après ces étapes:

1. **Capturer les logs complets**
   - Output Window dans Visual Studio
   - Logs de la page de test MQTT
   - Logs du broker MQTT (côté serveur)

2. **Informations réseau**
   - Résultat du ping
   - Résultat du test de connexion au port 1883
   - Configuration du firewall

3. **Version des composants**
   - Version de MQTTnet utilisée
   - Version du broker MQTT
   - Système d'exploitation

## 🎯 Test rapide de bout en bout

```bash
# Terminal 1: Écouter le topic
mosquitto_sub -h 172.31.254.110 -p 1883 -t "rfid/access" -v

# Terminal 2: Publier un message de test avec le format exact
mosquitto_pub -h 172.31.254.110 -p 1883 -t "rfid/access" -m "BADGE:TEST"
```

⚠️ **Important**: Notez qu'il n'y a AUCUN ESPACE dans `BADGE:TEST`.

Si ce test fonctionne, le problème vient de l'application. Sinon, le problème vient du broker ou du réseau.

## Format du payload

L'application envoie maintenant le format exact : `BADGE:<UID>` sans espace.

Exemples de messages publiés:
- `BADGE:1A2B3C4D`
- `BADGE:ABC12345`
- `BADGE:FEDCBA98`

Le format avec espace (`BADGE : <UID>`) n'est plus utilisé.
