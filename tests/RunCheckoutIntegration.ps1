$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
$id = [guid]::NewGuid().ToString('N')
$products = "##PmsProducts_$id"
$cart = "##PmsCart_$id"
$tempRoot = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath())
$work = Join-Path $tempRoot "pms-checkout-test-$id"
New-Item -ItemType Directory -Path $work | Out-Null
try {
    $sources = @()
    foreach ($file in @('PMS\Data\CheckoutRepository.cs', 'PMS\Data\InventoryData.cs')) {
        $source = [System.IO.File]::ReadAllText((Join-Path $root $file))
        $source = $source.Replace('dbo.mProduct', $products).Replace('dbo.ProductTable', $cart)
        $copy = Join-Path $work ([System.IO.Path]::GetFileName($file))
        [System.IO.File]::WriteAllText($copy, $source)
        $sources += $copy
    }
    foreach ($file in @('PMS\Data\ICheckoutRepository.cs', 'PMS\Models\CheckoutReceipt.cs',
        'PMS\Models\StockItem.cs', 'PMS\Models\OrderItem.cs', 'PMS\Models\OrderSummary.cs',
        'tests\CheckoutIntegration.cs')) {
        $sources += Join-Path $root $file
    }
    $exe = Join-Path $work 'CheckoutIntegration.exe'
    & $compiler /nologo /r:System.Data.dll "/out:$exe" $sources
    if ($LASTEXITCODE -ne 0) { throw 'Integration test compilation failed.' }
    & $exe $products $cart
    if ($LASTEXITCODE -ne 0) { throw 'Integration checks failed.' }
}
finally {
    $resolved = [System.IO.Path]::GetFullPath($work)
    if ($resolved -eq (Join-Path $tempRoot "pms-checkout-test-$id")) {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
