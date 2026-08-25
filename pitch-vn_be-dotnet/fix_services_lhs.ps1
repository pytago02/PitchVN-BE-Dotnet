$files = Get-ChildItem -Path "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\Services" -Recurse -Include *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw

    $changed = $false
    
    # LHS property renames
    $content = $content -replace "PreferredFoot\s*=", "FootId ="
    $content = $content -replace "RankTier\s*=", "RankId ="
    $content = $content -replace "PaymentMethod\s*=", "PaymentMethodId ="
    $content = $content -replace "PostType\s*=", "PostTypeId ="

    # Remove PreferredPosition mapping entirely since it's a list that needs inserting into player_positions
    $content = $content -replace "\s*PreferredPosition\s*=\s*dto\.PositionIds,?", ""
    $content = $content -replace "\s*entity\.PreferredPosition\s*=\s*dto\.PositionIds;?", ""

    if ($content -cne (Get-Content $file.FullName -Raw)) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
    }
}
