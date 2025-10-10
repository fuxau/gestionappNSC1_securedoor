# Script PowerShell pour tester l'API NSC1

Write-Host "🔍 Test de l'API NSC1" -ForegroundColor Cyan
Write-Host "==========================================`n" -ForegroundColor Cyan

$baseUrl = "https://kasalali.alwaysdata.net/API_NSC1"

# Test 1 : Connexion de base
Write-Host "Test 1 : Connexion de base" -ForegroundColor Yellow
Write-Host "URL: $baseUrl/" -ForegroundColor Gray
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/" -Method GET -ErrorAction Stop
    Write-Host "✅ Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Réponse (premiers 100 caractères):" -ForegroundColor Gray
    Write-Host $response.Content.Substring(0, [Math]::Min(100, $response.Content.Length)) -ForegroundColor White
} catch {
    Write-Host "❌ Erreur: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n------------------------------------------`n"

# Test 2 : Login
Write-Host "Test 2 : Authentification" -ForegroundColor Yellow
Write-Host "URL: $baseUrl/login" -ForegroundColor Gray
Write-Host "Method: POST" -ForegroundColor Gray
Write-Host "Body: {username: NSC1_API, password: ***}" -ForegroundColor Gray

$loginBody = @{
    username = "NSC1_API"
    password = "Jone_Porte!87-/"
} | ConvertTo-Json

try {
    $response = Invoke-WebRequest -Uri "$baseUrl/login" -Method POST `
        -ContentType "application/json" `
        -Body $loginBody `
        -ErrorAction Stop
    
    Write-Host "✅ Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Réponse:" -ForegroundColor Gray
    $jsonResponse = $response.Content | ConvertFrom-Json
    Write-Host $response.Content -ForegroundColor White
    
    if ($jsonResponse.token) {
        Write-Host "`n✅ Token JWT reçu!" -ForegroundColor Green
        $token = $jsonResponse.token
        
        # Test 3 : Récupération des personnes
        Write-Host "`n------------------------------------------`n"
        Write-Host "Test 3 : Récupération des personnes" -ForegroundColor Yellow
        Write-Host "URL: $baseUrl/personnes" -ForegroundColor Gray
        Write-Host "Method: GET" -ForegroundColor Gray
        Write-Host "Authorization: Bearer {token}" -ForegroundColor Gray
        
        try {
            $headers = @{
                "Authorization" = "Bearer $token"
            }
            $response = Invoke-WebRequest -Uri "$baseUrl/personnes" -Method GET `
                -Headers $headers `
                -ErrorAction Stop
            
            Write-Host "✅ Status: $($response.StatusCode)" -ForegroundColor Green
            $personnes = $response.Content | ConvertFrom-Json
            Write-Host "Nombre de personnes: $($personnes.Count)" -ForegroundColor White
            
            if ($personnes.Count -gt 0) {
                Write-Host "`nPremière personne:" -ForegroundColor Gray
                Write-Host ($personnes[0] | ConvertTo-Json) -ForegroundColor White
            }
        } catch {
            Write-Host "❌ Erreur: $($_.Exception.Message)" -ForegroundColor Red
            if ($_.Exception.Response) {
                $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
                $responseBody = $reader.ReadToEnd()
                Write-Host "Détails: $responseBody" -ForegroundColor Red
            }
        }
    }
} catch {
    Write-Host "❌ Erreur: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Status Code: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Red
    
    if ($_.Exception.Response) {
        try {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "Réponse du serveur: $responseBody" -ForegroundColor Red
        } catch {
            Write-Host "Impossible de lire la réponse du serveur" -ForegroundColor Red
        }
    }
}

Write-Host "`n==========================================`n" -ForegroundColor Cyan
Write-Host "📝 Résumé:" -ForegroundColor Cyan
Write-Host "- Si tous les tests sont ✅, l'API fonctionne correctement" -ForegroundColor White
Write-Host "- Si Test 1 échoue: Problème de connexion réseau" -ForegroundColor White
Write-Host "- Si Test 2 échoue: Problème d'authentification" -ForegroundColor White
Write-Host "- Si Test 3 échoue: Problème avec le token ou l'endpoint" -ForegroundColor White
Write-Host "`nCopie les résultats et partage-les pour diagnostic!" -ForegroundColor Yellow
