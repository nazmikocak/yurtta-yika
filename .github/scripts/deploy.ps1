# Sends the published site to MonsterASP.NET with Web Deploy.
param(
    [Parameter(Mandatory)] [string] $Source
)

$ErrorActionPreference = 'Stop'

foreach ($name in 'WEBDEPLOY_URL', 'WEBDEPLOY_SITE', 'WEBDEPLOY_USERNAME', 'WEBDEPLOY_PASSWORD') {
    if (-not [Environment]::GetEnvironmentVariable($name)) {
        throw "This secret is missing: $name"
    }
}

$tool = "$env:ProgramFiles\IIS\Microsoft Web Deploy V3\msdeploy.exe", "${env:ProgramFiles(x86)}\IIS\Microsoft Web Deploy V3\msdeploy.exe" |
    Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $tool) {
    throw 'Web Deploy is not installed on this machine.'
}

# The control panel shows the server with or without the protocol, the port and the path.
$site = $env:WEBDEPLOY_SITE.Trim()
$server = $env:WEBDEPLOY_URL.Trim() -replace '^https?://' -replace '[:/].*$'
$address = "https://${server}:8172/msdeploy.axd?site=$site"
$folder = (Resolve-Path $Source).Path

# Files that exist only on the server stay: App_Data/keys holds the keys of the open sessions.
# AppOffline stops the application during the copy, because the files of a running one are locked.
& $tool -verb:sync `
    "-source:contentPath='$folder'" `
    "-dest:contentPath='$site',computerName='$address',userName='$($env:WEBDEPLOY_USERNAME.Trim())',password='$($env:WEBDEPLOY_PASSWORD.Trim())',authType='Basic',includeAcls='False'" `
    -enableRule:DoNotDeleteRule `
    -enableRule:AppOffline `
    -disableLink:AppPoolExtension -disableLink:ContentExtension -disableLink:CertificateExtension `
    -retryAttempts:5 -retryInterval:5000

if ($LASTEXITCODE -ne 0) {
    throw "Web Deploy failed with code $LASTEXITCODE."
}
