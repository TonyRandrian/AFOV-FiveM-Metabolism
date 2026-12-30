$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dist = Join-Path $root 'dist'

# PowerShell ne s'arrête pas quand dotnet ou npm échoue : chaque étape vérifie son propre résultat
function Invoke-Step([string] $name, [scriptblock] $command) {
    & $command
    if ($LASTEXITCODE -ne 0) { throw "$name failed" }
}

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }

# 1. Les tests d'abord : un build qui casse une règle ne doit pas produire de ressource
Invoke-Step 'Tests' { dotnet test (Join-Path $root 'Afov.Metabolism.slnx') -c Release }

# 2. Les DLL serveur et client
Invoke-Step 'Server publish' { dotnet publish (Join-Path $root 'src/Afov.Metabolism.Server') -c Release -o (Join-Path $dist 'server') }
Invoke-Step 'Client publish' { dotnet publish (Join-Path $root 'src/Afov.Metabolism.Client') -c Release -o (Join-Path $dist 'client') }

# 3. L'UI
Invoke-Step 'UI install' { npm --prefix (Join-Path $root 'ui') ci }
Invoke-Step 'UI build' { npm --prefix (Join-Path $root 'ui') run build }
Copy-Item (Join-Path $root 'ui/dist') (Join-Path $dist 'ui') -Recurse

# 4. Config et manifeste
Copy-Item (Join-Path $root 'config') (Join-Path $dist 'config') -Recurse
Copy-Item (Join-Path $root 'fxmanifest.lua') $dist

Write-Host "Resource built in $dist"