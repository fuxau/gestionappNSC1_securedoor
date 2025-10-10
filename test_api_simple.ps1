# Test simple et rapide de l'API

Write-Host "`n🔍 Test API NSC1 - Version Simple`n" -ForegroundColor Cyan

$baseUrl = "https://kasalali.alwaysdata.net/API_NSC1"

# Test de login
Write-Host "Test: Authentification..." -ForegroundColor Yellow

try {
    $body = @{
        username = "NSC1_API"
        password = "Jone_Porte!87-/"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$baseUrl/login" `
        -Method POST `
        -Body $body `
        -ContentType "application/json" `
        -ErrorAction Stop
    
    if ($response.token) {
        Write-Host "✅ SUCCÈS - Token reçu!" -ForegroundColor Green
        Write-Host "Token (premiers 50 caractères): $($response.token.Substring(0, 50))..." -ForegroundColor Gray
        
        # Test récupération personnes
        Write-Host "`nTest: Récupération des personnes..." -ForegroundColor Yellow
        
        $headers = @{
            "Authorization" = "Bearer $($response.token)"
        }
        
        $personnes = Invoke-RestMethod -Uri "$baseUrl/personnes" `
            -Method GET `
            -Headers $headers `
            -ErrorAction Stop
        
        Write-Host "✅ SUCCÈS - $($personnes.Count) personnes récupérées!" -ForegroundColor Green
        
        Write-Host "`n🎉 L'API fonctionne parfaitement!" -ForegroundColor Green
        Write-Host "Le problème vient donc de l'application MAUI.`n" -ForegroundColor Yellow
        
    } else {
        Write-Host "❌ ÉCHEC - Pas de token dans la réponse" -ForegroundColor Red
    }
    
} catch {
    Write-Host "❌ ÉCHEC - Erreur: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "`nL'API ne répond pas correctement." -ForegroundColor Yellow
    Write-Host "Vérifie ta connexion internet et l'URL de l'API.`n" -ForegroundColor Yellow
}
