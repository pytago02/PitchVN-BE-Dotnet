$files = Get-ChildItem -Path "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services" -Recurse -Include *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw

    $changed = $false

    if ($content -match "\.Type\b") {
        if ($file.FullName -like "*Challenge*") {
            $content = $content -replace "\.Type\b", ".ChallengeTypeId"
        } else {
            $content = $content -replace "\.Type\b", ".PitchTypeId"
        }
        $changed = $true
    }
    if ($content -match "\.Format\b") {
        if ($file.FullName -like "*Challenge*") {
            $content = $content -replace "\.Format\b", ".ChallengeFormatId"
        } else {
            $content = $content -replace "\.Format\b", ".TournamentFormatId"
        }
        $changed = $true
    }
    if ($content -match "\.IndividualSubtype\b") {
        $content = $content -replace "\.IndividualSubtype\b", ".ChallengeIndividualSubtypeId"
        $changed = $true
    }
    if ($content -match "\.FeeSplit\b") {
        $content = $content -replace "\.FeeSplit\b", ".ChallengeFeeSplitId"
        $changed = $true
    }
    if ($content -match "\.TargetRanks\b") {
        $content = $content -replace ".*TargetRanks.*\n", ""
        $changed = $true
    }
    if ($content -match "\.NeededPositions\b") {
        $content = $content -replace ".*NeededPositions.*\n", ""
        $changed = $true
    }
    if ($content -match "\.PostType\b") {
        $content = $content -replace "\.PostType\b", ".PostTypeId"
        $changed = $true
    }

    if ($changed) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
    }
}
