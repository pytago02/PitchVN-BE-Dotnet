$files = @(
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\ChallengeService\ChallengeService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\SubPitcheService\SubPitcheService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\TournamentService\TournamentService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\PlayerProfileService\PlayerProfileService.cs"
)

foreach ($file in $files) {
    $content = Get-Content $file -Raw
    
    $content = $content -replace '(?m)^\s*(entity\.Type\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.IndividualSubtype\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.Format\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.FeeSplit\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.PositionIds\s*=.*)', '// $1'

    Set-Content -Path $file -Value $content -Encoding UTF8
}
