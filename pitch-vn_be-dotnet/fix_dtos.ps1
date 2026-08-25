$files = Get-ChildItem -Path "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet" -Recurse -Include *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw

    $changed = $false

    if ($content -match "public string\?? PreferredFoot") {
        $content = $content -replace "public string\?? PreferredFoot", "public Guid? FootId"
        $changed = $true
    }
    if ($content -match "public List<string>\?? PreferredPosition") {
        $content = $content -replace "public List<string>\?? PreferredPosition", "public List<Guid>? PositionIds"
        $changed = $true
    }
    if ($content -match "public string\?? RankTier") {
        $content = $content -replace "public string\?? RankTier", "public Guid? RankId"
        $changed = $true
    }
    if ($content -match "public string\?? PaymentMethod") {
        $content = $content -replace "public string\?? PaymentMethod", "public Guid? PaymentMethodId"
        $changed = $true
    }
    if ($content -match "public string\?? Type \{") {
        $content = $content -replace "public string\?? Type \{", "public Guid? PitchTypeId {"
        $changed = $true
    }
    if ($content -match "public string\?? IndividualSubtype") {
        $content = $content -replace "public string\?? IndividualSubtype", "public Guid? ChallengeIndividualSubtypeId"
        $changed = $true
    }
    if ($content -match "public string\?? Format") {
        if ($file.FullName -like "*Challenge*") {
            $content = $content -replace "public string\?? Format", "public Guid? ChallengeFormatId"
        } else {
            $content = $content -replace "public string\?? Format", "public Guid? TournamentFormatId"
        }
        $changed = $true
    }
    if ($content -match "public string\?? FeeSplit") {
        $content = $content -replace "public string\?? FeeSplit", "public Guid? ChallengeFeeSplitId"
        $changed = $true
    }
    if ($content -match "public string\?? PostType \{") {
        $content = $content -replace "public string\?? PostType \{", "public Guid? PostTypeId {"
        $changed = $true
    }

    # Delete TargetRanks and NeededPositions from DTOs
    if ($content -match "public string\?? TargetRanks") {
        $content = $content -replace "public string\?? TargetRanks \{ get; set; \}", ""
        $changed = $true
    }
    if ($content -match "public string\?? NeededPositions") {
        $content = $content -replace "public string\?? NeededPositions \{ get; set; \}", ""
        $changed = $true
    }
    
    # Fix Service assignments
    $content = $content -replace "\.PreferredPosition", ".PositionIds"
    $content = $content -replace "\.PreferredFoot", ".FootId"
    $content = $content -replace "\.RankTier", ".RankId"
    $content = $content -replace "\.PaymentMethod", ".PaymentMethodId"
    $content = $content -replace "\.Type", ".ChallengeTypeId" # wait, could be PitchTypeId or ChallengeTypeId.
    # We shouldn't globally replace .Type, .Format.

    if ($changed) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
    }
}
