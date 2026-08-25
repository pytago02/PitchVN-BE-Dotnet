$files = Get-ChildItem -Path "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\DTOs" -Recurse -Include *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw

    $changed = $false

    if ($content -match "public string\?? Type\s*\{") {
        if ($file.FullName -like "*Challenge*") {
            $content = $content -replace "public string\?? Type\s*\{", "public Guid? ChallengeTypeId {"
        } else {
            $content = $content -replace "public string\?? Type\s*\{", "public Guid? PitchTypeId {"
        }
        $changed = $true
    }
    if ($content -match "public string\?? Format\s*\{") {
        if ($file.FullName -like "*Challenge*") {
            $content = $content -replace "public string\?? Format\s*\{", "public Guid? ChallengeFormatId {"
        } else {
            $content = $content -replace "public string\?? Format\s*\{", "public Guid? TournamentFormatId {"
        }
        $changed = $true
    }
    if ($content -match "public string\?? IndividualSubtype\s*\{") {
        $content = $content -replace "public string\?? IndividualSubtype\s*\{", "public Guid? ChallengeIndividualSubtypeId {"
        $changed = $true
    }
    if ($content -match "public string\?? FeeSplit\s*\{") {
        $content = $content -replace "public string\?? FeeSplit\s*\{", "public Guid? ChallengeFeeSplitId {"
        $changed = $true
    }

    if ($changed) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
    }
}
