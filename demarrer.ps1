# Prepare et lance le projet : outils, base, donnees, site.
# -Remplacer : sauvegarde l'ancienne base dans Documents, puis la remplace par les donnees du projet.
param([switch]$Remplacer)

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$env:Path += ";$HOME\.dotnet\tools"
$base = 'GestionBibliothequeDB'

function Stop-Script($message) { Write-Host $message -ForegroundColor Red; exit 1 }

function Invoke-Sql($sql) {
    $connexion = New-Object System.Data.SqlClient.SqlConnection "Server=(localdb)\MSSQLLocalDB;Database=$base;Integrated Security=True;Pooling=False"
    $connexion.Open()
    try {
        # GO n'est pas du SQL : il separe les blocs a envoyer un par un.
        foreach ($bloc in [regex]::Split($sql, '(?m)^GO\r?$')) {
            $commande = $connexion.CreateCommand()
            $commande.CommandText = $bloc
            $commande.ExecuteScalar()
        }
    }
    finally { $connexion.Close() }
}

function Update-Base {
    dotnet ef database update --no-build | Out-Null
    if ($LASTEXITCODE -ne 0) { Stop-Script "La base n'a pas pu etre creee. Lance : dotnet ef database update" }
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue) -or -not (dotnet --list-sdks | Select-String '^11\.')) {
    Stop-Script 'Il manque le SDK .NET 11. Lance : winget install Microsoft.DotNet.SDK.11'
}
if (-not (Test-Path "$env:ProgramFiles\Microsoft SQL Server\*\Tools\Binn\SqlLocalDB.exe")) {
    Stop-Script 'Il manque LocalDB. Visual Studio Installer > Modify > Individual components > SQL Server Express LocalDB.'
}
if (-not (Get-Command dotnet-ef -ErrorAction SilentlyContinue)) { dotnet tool install --global dotnet-ef --version 11.0.1 }

dotnet build GestionBibliotheque.csproj
if ($LASTEXITCODE -ne 0) { Stop-Script 'La compilation a echoue. Si le site tourne deja, arrete-le (Ctrl+C) et recommence.' }

Update-Base
$compter = 'SELECT (SELECT COUNT(*) FROM Livres) + (SELECT COUNT(*) FROM Etudiants)'
if ($Remplacer -and (Invoke-Sql $compter) -gt 0) {
    $copie = Join-Path ([Environment]::GetFolderPath('MyDocuments')) "$base-$(Get-Date -Format yyyyMMdd-HHmmss).bak"
    Invoke-Sql "BACKUP DATABASE [$base] TO DISK = N'$($copie.Replace("'", "''"))'"
    Write-Host "Ancienne base sauvegardee : $copie"
    dotnet ef database drop --force --no-build | Out-Null
    if ($LASTEXITCODE -ne 0) { Stop-Script "L'ancienne base n'a pas pu etre supprimee." }
    Update-Base
}

if ((Invoke-Sql $compter) -eq 0) {
    Invoke-Sql ([IO.File]::ReadAllText("$PSScriptRoot\donnees-bibliotheque.sql")) | Out-Null
    Write-Host 'Donnees ajoutees.' -ForegroundColor Green
}
else {
    Write-Host 'La base contient deja des donnees : elles sont gardees. Pour les remplacer : .\demarrer.cmd -Remplacer' -ForegroundColor Yellow
}

# Le site cree le compte au demarrage avec ce mot de passe. Il n'est pas garde sur le PC.
$bibliothecaires = "SELECT COUNT(*) FROM AspNetUserRoles ur JOIN AspNetRoles r ON r.Id = ur.RoleId WHERE r.Name = 'Bibliothecaire'"
if ((Invoke-Sql $bibliothecaires) -eq 0) {
    Write-Host 'Premier lancement : choisis le mot de passe du compte bibliothecaire@example.com' -ForegroundColor Yellow
    do { $motDePasse = Read-Host 'Mot de passe (8 caracteres minimum)' } while ($motDePasse.Length -lt 8)
    $env:Bibliothecaire__MotDePasse = $motDePasse
}

Write-Host 'Site : http://localhost:5025 (Ctrl+C pour arreter)' -ForegroundColor Green
dotnet run --no-build --launch-profile http
