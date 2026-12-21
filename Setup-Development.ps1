# Run once in a fresh checkout with Windows PowerShell 5.1 and SQL Server LocalDB.
$ErrorActionPreference = 'Stop'
$config = Join-Path $PSScriptRoot 'Web.Local.config'
if (Test-Path -LiteralPath $config) {
    throw 'Web.Local.config already exists. Move it outside the checkout to create a new development database, or keep using your current database.'
}
$scripts = @(
    'Sql\DevelopmentSchema.sql', 'St\HrmsProcedures.sql', 'Sql\MaithaliModules.sql',
    'Sql\Tickets_Procedures.sql', 'Sql\Promotion.sql', 'Sql\Resignation.sql',
    'Sql\Termination.sql', 'Sql\SQL(nishant).sql', 'Sql\sql2(nishant).sql',
    'Sql\VarunModules.sql', 'Sql\DevelopmentSeed.sql'
)
foreach ($script in $scripts) {
    if (!(Test-Path -LiteralPath (Join-Path $PSScriptRoot $script))) { throw "Missing $script" }
}
$password = [guid]::NewGuid().ToString('N')
$key = [Security.Cryptography.Rfc2898DeriveBytes]::new($password, 16, 600000, [Security.Cryptography.HashAlgorithmName]::SHA256)
try {
    $hash = 'pbkdf2-sha256:' + [Convert]::ToBase64String($key.Salt) + ':' + [Convert]::ToBase64String($key.GetBytes(32))
} finally { $key.Dispose() }

# A unique database keeps separate checkouts independent and never modifies an existing catalog.
$name = 'HRMS_Demo_' + [guid]::NewGuid().ToString('N').Substring(0, 12)
$server = 'Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Connect Timeout=30'
$created = $false
$transaction = $null
$db = [Data.SqlClient.SqlConnection]::new("$server;Initial Catalog=master")
try {
    $db.Open()
    $cmd = $db.CreateCommand()
    $cmd.CommandText = "CREATE DATABASE [$name]"
    [void]$cmd.ExecuteNonQuery()
    $created = $true
    $db.ChangeDatabase($name)
    $cmd.CommandTimeout = 90
    $transaction = $db.BeginTransaction()
    $cmd.Transaction = $transaction
    foreach ($script in $scripts) {
        Write-Host "Installing $script"
        $sql = Get-Content -LiteralPath (Join-Path $PSScriptRoot $script) -Raw -Encoding UTF8
        $number = 0
        foreach ($batch in ($sql -split '(?im)^[ \t]*GO[ \t]*\r?$')) {
            $number++
            if (!$batch.Trim()) { continue }
            if ($batch -match '(?im)^\s*USE\s+') { throw "Unexpected database switch in $script" }
            $cmd.CommandText = $batch
            try { [void]$cmd.ExecuteNonQuery() }
            catch { throw "$script batch $number failed. $_" }
        }
    }
    $cmd.CommandText = 'INSERT dbo.HrmsPasswordCredentials (UserId,Email,PasswordHash) SELECT UserId,Email,@hash FROM dbo.[User]'
    [void]$cmd.Parameters.AddWithValue('@hash', $hash)
    if ($cmd.ExecuteNonQuery() -ne 3) { throw 'Expected three local accounts.' }
    $transaction.Commit()
    $settings = "<appSettings><add key='HrmsConnectionString' value='$server;Initial Catalog=$name' /></appSettings>"
    New-Item -Path $config -ItemType File -Value $settings | Out-Null
} catch {
    if ($created) {
        if ($transaction -and $transaction.Connection) { $transaction.Rollback() }
        $db.ChangeDatabase("master")
        $cleanup = $db.CreateCommand()
        $cleanup.CommandText = "DROP DATABASE [$name]"
        [void]$cleanup.ExecuteNonQuery()
    }
    throw
} finally { $db.Dispose() }
Write-Host "Created $name. Save this local password now."
Write-Host "admin@example.test, manager@example.test, employee@example.test"
Write-Host "Local password: $password"
