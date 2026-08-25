$files = Get-ChildItem -Path "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services" -Recurse -Include *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw

    $changed = $false
    
    # Cast fixes for assignments
    $content = $content -replace "ChallengeTypeId = (.*?)dto.ChallengeTypeId\b", "ChallengeTypeId = $1dto.ChallengeTypeId ?? Guid.Empty"
    $content = $content -replace "PitchTypeId = (.*?)dto.PitchTypeId\b", "PitchTypeId = $1dto.PitchTypeId ?? Guid.Empty"
    $content = $content -replace "ChallengeFormatId = (.*?)dto.ChallengeFormatId\b", "ChallengeFormatId = $1dto.ChallengeFormatId ?? Guid.Empty"
    $content = $content -replace "TournamentFormatId = (.*?)dto.TournamentFormatId\b", "TournamentFormatId = $1dto.TournamentFormatId ?? Guid.Empty"

    # Property renames that might have been missed
    $content = $content -replace "\.RankTier", ".RankId"
    $content = $content -replace "\.PreferredFoot", ".FootId"
    $content = $content -replace "\.PreferredPosition", ".PositionIds"
    $content = $content -replace "\.PaymentMethod", ".PaymentMethodId"

    if ($content -cne (Get-Content $file.FullName -Raw)) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
    }
}
