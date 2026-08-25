$files = Get-ChildItem -Path "c:\Users\pytag\Documents\PitchVN\pitch-vn_be-dotnet\pitch-vn_be-dotnet\DTOs" -Recurse -Include *.cs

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

    if ($changed) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
    }
}
