param(
    [string]$Server = '(localdb)\MSSQLLocalDB',
    [string]$Database = 'HRMS_Pulse360'
)

$ErrorActionPreference = 'Stop'
# Run on an HRMS database restored from the original plaintext-password backup.
$assembly = Join-Path (Split-Path -Parent $PSScriptRoot) 'bin/HRMS_Main.dll'
Add-Type -Path $assembly

$settings = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$settings["Data Source"] = $Server
$settings["Initial Catalog"] = $Database
$settings["Integrated Security"] = $true
$connection = New-Object System.Data.SqlClient.SqlConnection $settings.ConnectionString
try {
    $connection.Open()
    $transaction = $connection.BeginTransaction([System.Data.IsolationLevel]::Serializable)
    try {
        $read = $connection.CreateCommand()
        $read.Transaction = $transaction
        $read.CommandText = "SELECT UserId, PasswordHash FROM dbo.[User] WITH (UPDLOCK) WHERE PasswordHash NOT LIKE 'pbkdf2-sha256:%'"
        $accounts = New-Object 'System.Collections.Generic.List[object]'
        try {
            $rows = $read.ExecuteReader()
            try {
                while ($rows.Read()) {
                    $password = $rows.GetString(1)
                    if ($password -match '^(\$|AQAAAA|pbkdf2)') { throw 'Found a password in an unexpected format. No changes were saved.' }
                    $accounts.Add(@{
                        Id = $rows.GetInt32(0)
                        Old = $password
                        Hash = [HRMS_Main.Services.AuthService]::HashPassword($password)
                    })
                }
            } finally { $rows.Dispose() }
        } finally { $read.Dispose() }

        $update = $connection.CreateCommand()
        $update.Transaction = $transaction
        $update.CommandType = [System.Data.CommandType]::StoredProcedure
        $update.CommandText = 'dbo.Hrms_UpgradePassword'
        $null = $update.Parameters.Add('@id', [System.Data.SqlDbType]::Int)
        $null = $update.Parameters.Add('@hash', [System.Data.SqlDbType]::NVarChar, -1)
        $null = $update.Parameters.Add('@old', [System.Data.SqlDbType]::NVarChar, -1)
        try {
            foreach ($account in $accounts) {
                $update.Parameters['@id'].Value = $account.Id
                $update.Parameters['@hash'].Value = $account.Hash
                $update.Parameters['@old'].Value = $account.Old
                $null = $update.ExecuteNonQuery()
            }
        } finally { $update.Dispose() }
        $transaction.Commit()
        Write-Output "Passwords hashed: $($accounts.Count)"
    } finally { $transaction.Dispose() }
} finally { $connection.Dispose() }