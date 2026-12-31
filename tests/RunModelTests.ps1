$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler)) { throw 'The .NET Framework C# compiler was not found.' }

$root = Split-Path -Parent $PSScriptRoot
$sources = @('tests\StockItemTests.cs', 'PMS\Models\StockItem.cs', 'PMS\Models\OfferPricing.cs',
    'PMS\Models\CatalogSizeDisplay.cs', 'PMS\Models\CatalogProduct.cs', 'PMS\Models\IPriceCalculator.cs',
    'PMS\Models\OrderItem.cs', 'PMS\Models\OrderSummary.cs') | ForEach-Object {
        (Resolve-Path -LiteralPath (Join-Path $root $_)).Path
    }
$output = Join-Path ([System.IO.Path]::GetTempPath()) ('pms-model-tests-' + [guid]::NewGuid() + '.exe')
try {
    & $compiler /nologo "/out:$output" $sources
    if ($LASTEXITCODE -ne 0) { throw 'Test compilation failed.' }
    & $output
    if ($LASTEXITCODE -ne 0) { throw 'Model checks failed.' }
}
finally {
    if (Test-Path -LiteralPath $output) { Remove-Item -LiteralPath $output }
}
