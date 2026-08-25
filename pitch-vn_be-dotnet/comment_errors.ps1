$files = @(
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\ChallengeService\ChallengeService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\SubPitcheService\SubPitcheService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\TournamentService\TournamentService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\PlayerProfileService\PlayerProfileService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\PostService\PostService.cs",
    "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services\TeamService\TeamService.cs"
)

foreach ($file in $files) {
    $content = Get-Content $file -Raw
    
    $content = $content -replace '(?m)^\s*(entity\.ChallengeTypeId\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.ChallengeIndividualSubtypeId\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.ChallengeFormatId\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.ChallengeFeeSplitId\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.PitchTypeId\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.TournamentFormatId\s*=.*)', '// $1'
    $content = $content -replace '(?m)^\s*(entity\.PostTypeId\s*=.*)', '// $1'

    Set-Content -Path $file -Value $content -Encoding UTF8
}
