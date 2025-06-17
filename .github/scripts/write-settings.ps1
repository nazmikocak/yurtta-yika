# Writes the live settings from the environment variables that the workflow fills with the secrets.
param(
    [Parameter(Mandatory)] [string] $Path,
    [Parameter(Mandatory)] [string] $BaseUrl
)

$ErrorActionPreference = 'Stop'

$names = 'DB_CONNECTION', 'GOOGLE_CLIENT_ID', 'GOOGLE_CLIENT_SECRET', 'MICROSOFT_CLIENT_ID', 'MICROSOFT_CLIENT_SECRET',
    'MAIL_SENDER_EMAIL', 'MAIL_APP_PASSWORD', 'NATIONAL_ID_HASH_KEY', 'AUTOMAPPER_LICENSE_KEY'

$values = @{}
foreach ($name in $names) {
    $values[$name] = "$([Environment]::GetEnvironmentVariable($name))".Trim()
}

$missing = $names | Where-Object { -not $values[$_] }
if ($missing) {
    throw "These secrets are missing: $($missing -join ', ')"
}

$settings = [ordered]@{
    ConnectionStrings  = @{ DatabaseConnection = $values.DB_CONNECTION }
    OAuthSettings      = [ordered]@{
        Google    = [ordered]@{
            ClientId     = $values.GOOGLE_CLIENT_ID
            ClientSecret = $values.GOOGLE_CLIENT_SECRET
            RedirectUri  = '/giris/google/donus'
        }
        Microsoft = [ordered]@{
            ClientId     = $values.MICROSOFT_CLIENT_ID
            ClientSecret = $values.MICROSOFT_CLIENT_SECRET
            TenantId     = 'common'
            RedirectUri  = '/giris/microsoft/donus'
        }
    }
    MailSettings       = [ordered]@{
        Host        = 'smtp.gmail.com'
        Port        = 587
        SenderEmail = $values.MAIL_SENDER_EMAIL
        SenderName  = 'Yurtta Yıka'
        AppPassword = $values.MAIL_APP_PASSWORD
    }
    SecuritySettings   = @{ NationalIdHashKey = $values.NATIONAL_ID_HASH_KEY }
    AutoMapperSettings = @{ LicenseKey = $values.AUTOMAPPER_LICENSE_KEY }
    AppSettings        = @{ BaseUrl = $BaseUrl.TrimEnd('/') }
}

$settings | ConvertTo-Json -Depth 5 | Set-Content $Path -Encoding utf8
Write-Host "The settings are written to $Path."
