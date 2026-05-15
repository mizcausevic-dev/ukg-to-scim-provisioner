$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$screenshots = Join-Path $repoRoot "screenshots"
$stdout = Join-Path $screenshots "app.stdout.log"
$stderr = Join-Path $screenshots "app.stderr.log"
$port = "5108"
$process = $null

New-Item -ItemType Directory -Force -Path $screenshots | Out-Null

function Wait-ForUrl {
    param([string]$Url)
    for ($i = 0; $i -lt 90; $i++) {
        try {
            Invoke-WebRequest -Uri $Url -UseBasicParsing | Out-Null
            return
        } catch {
            Start-Sleep -Seconds 1
        }
    }
    throw "Timed out waiting for $Url"
}

try {
    $env:ASPNETCORE_URLS = "http://127.0.0.1:$port"
    $process = Start-Process -FilePath "dotnet" `
        -ArgumentList "run", "--no-build", "--no-launch-profile" `
        -WorkingDirectory $repoRoot `
        -RedirectStandardOutput $stdout `
        -RedirectStandardError $stderr `
        -PassThru

    Wait-ForUrl "http://127.0.0.1:$port/"

    $routes = @(
        "/",
        "/mapping-board",
        "/reconciliation",
        "/dry-run",
        "/verification",
        "/docs",
        "/api/dashboard/summary",
        "/api/sample"
    )

    foreach ($route in $routes) {
        $response = Invoke-WebRequest -Uri ("http://127.0.0.1:{0}{1}" -f $port, $route) -UseBasicParsing
        if ($response.StatusCode -ne 200) {
            throw "Route $route returned $($response.StatusCode)"
        }
    }
} finally {
    if ($process -and -not $process.HasExited) {
        Stop-Process -Id $process.Id -Force
    }
}
