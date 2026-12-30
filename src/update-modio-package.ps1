param(
    [Parameter(Mandatory = $true)]
    [string]$dependencyFilePath,

    [Parameter(Mandatory = $true)]
    [string]$gameName,

    [Parameter(Mandatory = $true)]
    [string]$modName,

    [Parameter(Mandatory = $false)]
    [switch]$checkOnly
)

$content = Get-Content -Path $dependencyFilePath -Raw

$fileIdMatches = [regex]::Matches($content, '(?m)^\$fileId\s*=\s*(\d+)\s*$')
if ($fileIdMatches.Count -eq 0) {
    Write-Warning "⚠️ No `$fileId assignment found in $dependencyFilePath."
    exit 1
}

if ($fileIdMatches.Count -gt 1) {
    Write-Warning "⚠️ Multiple `$fileId assignments found in $dependencyFilePath."
    exit 1
}

$fileIdGroup = $fileIdMatches[0].Groups[1]
$currentFileId = [long]$fileIdGroup.Value

Write-Host "🔃 Current File ID`n`n$currentFileId`n"

# The public mod.io API requires an API key; the web endpoint accepts anonymous
# requests when identified as the mod.io web client.
$headers = @{
    "Accept"         = "application/json"
    "X-Modio-Origin" = "web"
}

$uri = "https://mod.io/v1/games/@$gameName/mods/@$modName/files?_limit=100&_sort=-date_added"

try {
    $response = Invoke-RestMethod -Uri $uri -Headers $headers
}
catch {
    Write-Warning "⚠️  Failed to retrieve files for $modName from mod.io: $($_.Exception.Message)"
    exit 1
}

$files = @($response.data)
if ($files.Count -eq 0) {
    Write-Warning "⚠️  No files found for $modName on mod.io."
    exit 1
}

$latestFile = $files | Sort-Object -Property date_added -Descending | Select-Object -First 1
$currentFile = $files | Where-Object { [string]$_.id -eq [string]$currentFileId } | Select-Object -First 1

$currentVersion = if ($null -ne $currentFile) { $currentFile.version } else { "unknown" }
$latestVersion = $latestFile.version

Write-Host "⬆️  Latest Version`n`n$latestVersion ($($latestFile.id))`n"

if ([string]$latestFile.id -eq [string]$currentFileId) {
    Write-Host "✅  $modName is up-to-date."
    return @{
        SourceVersion = $currentVersion
        TargetVersion = $latestVersion
        SourceFileId  = $currentFileId
        TargetFileId  = [long]$latestFile.id
        Updated       = $false
    }
}

Write-Host "📦  Update available: $currentVersion ($currentFileId) -> $latestVersion ($($latestFile.id))"

if (-not $checkOnly) {
    $newContent = $content.Substring(0, $fileIdGroup.Index) +
        [string]$latestFile.id +
        $content.Substring($fileIdGroup.Index + $fileIdGroup.Length)
    Set-Content -Path $dependencyFilePath -Value $newContent -NoNewline -Encoding utf8NoBOM
}

return @{
    SourceVersion = $currentVersion
    TargetVersion = $latestVersion
    SourceFileId  = $currentFileId
    TargetFileId  = [long]$latestFile.id
    Updated       = $true
}
