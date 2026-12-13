param(
    [string]$Server = '(localdb)\MSSQLLocalDB',
    [string]$Database = 'Pulse360_FinalDb',
    [string]$SourceDatabase = 'HRMS_Pulse360',
    [switch]$AllowPlaintextDevelopmentPasswords
)

$ErrorActionPreference = 'Stop'
$settings = [Data.SqlClient.SqlConnectionStringBuilder]::new()
$settings.DataSource = $Server
$settings.InitialCatalog = $Database
$settings.IntegratedSecurity = $true
$identifier = [Data.SqlClient.SqlCommandBuilder]::new()
try { $source = $identifier.QuoteIdentifier($SourceDatabase) }
finally { $identifier.Dispose() }

if ($AllowPlaintextDevelopmentPasswords) {
    $assembly = Join-Path (Split-Path -Parent $PSScriptRoot) 'bin/HRMS_Main.dll'
    Add-Type -Path $assembly
}

$connection = [Data.SqlClient.SqlConnection]::new($settings.ConnectionString)
try {
    $connection.Open()
    $transaction = $connection.BeginTransaction([Data.IsolationLevel]::Serializable)
    try {
        $accounts = [Collections.Generic.List[object]]::new()
        $read = $connection.CreateCommand()
        $read.Transaction = $transaction
        $read.CommandText = @"
SELECT u.UserId, u.Email, sourceUser.PasswordHash
FROM dbo.[User] u
JOIN $source.dbo.[User] sourceUser
    ON sourceUser.UserId = u.UserId AND sourceUser.Email COLLATE DATABASE_DEFAULT = u.Email
LEFT JOIN dbo.HrmsPasswordCredentials existing ON existing.UserId = u.UserId AND existing.Email = u.Email
WHERE existing.UserId IS NULL AND LEN(u.Email) BETWEEN 1 AND 256;
"@
        try {
            $reader = $read.ExecuteReader()
            try {
                while ($reader.Read()) {
                    $hash = $reader.GetString(2)
                    if (!$hash.StartsWith('pbkdf2-sha256:', [StringComparison]::Ordinal)) {
                        if (!$AllowPlaintextDevelopmentPasswords -or [string]::IsNullOrEmpty($hash)) { continue }
                        if ($hash -match '^($|AQAAAA|pbkdf2)') {
                            throw 'An unsupported password format was found. The import was rolled back.'
                        }
                        $hash = [HRMS_Main.Services.AuthService]::HashPassword($hash)
                    }
                    $accounts.Add(@{ Id = $reader.GetInt32(0); Email = $reader.GetString(1); Hash = $hash })
                }
            } finally { $reader.Dispose() }
        } finally { $read.Dispose() }

        $write = $connection.CreateCommand()
        $write.Transaction = $transaction
        $write.CommandText = @'
UPDATE dbo.HrmsPasswordCredentials SET Email = @email, PasswordHash = @hash
WHERE UserId = @id AND Email <> @email;
IF @@ROWCOUNT = 0
    INSERT dbo.HrmsPasswordCredentials(UserId, Email, PasswordHash)
    SELECT @id, @email, @hash
    WHERE NOT EXISTS (SELECT 1 FROM dbo.HrmsPasswordCredentials WHERE UserId = @id);
'@
        try {
            $null = $write.Parameters.Add('@id', [Data.SqlDbType]::Int)
            $null = $write.Parameters.Add('@email', [Data.SqlDbType]::NVarChar, 256)
            $null = $write.Parameters.Add('@hash', [Data.SqlDbType]::NVarChar, 512)
            foreach ($account in $accounts) {
                $write.Parameters['@id'].Value = $account.Id
                $write.Parameters['@email'].Value = $account.Email
                $write.Parameters['@hash'].Value = $account.Hash
                $null = $write.ExecuteNonQuery()
            }
        } finally { $write.Dispose() }

        $transaction.Commit()
        Write-Output "Imported HRMS credentials: $($accounts.Count)"
    } finally { $transaction.Dispose() }
} finally { $connection.Dispose() }
