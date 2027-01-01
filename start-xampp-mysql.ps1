$ErrorActionPreference = "Stop"

$XamppRoot = "D:\xampp"
$MysqlStartScript = Join-Path $XamppRoot "mysql_start.bat"

if (-not (Test-Path -LiteralPath $MysqlStartScript -PathType Leaf)) {
    throw "Nem található az XAMPP MySQL indítófájlja: $MysqlStartScript"
}

function Test-MySqlPort {
    $client = New-Object System.Net.Sockets.TcpClient
    try {
        $client.Connect("127.0.0.1", 3306)
        return $true
    }
    catch [System.Net.Sockets.SocketException] {
        return $false
    }
    finally {
        $client.Dispose()
    }
}

if (Test-MySqlPort) {
    Write-Host "Az XAMPP MySQL/MariaDB már figyel a 127.0.0.1:3306 címen."
    exit 0
}

$arguments = '/c call "{0}"' -f $MysqlStartScript
$serverProcess = Start-Process `
    -FilePath $env:ComSpec `
    -ArgumentList $arguments `
    -WorkingDirectory $XamppRoot `
    -PassThru

for ($attempt = 0; $attempt -lt 30; $attempt++) {
    Start-Sleep -Seconds 1
    if (Test-MySqlPort) {
        Write-Host "Az XAMPP MySQL/MariaDB elindult a 127.0.0.1:3306 címen."
        Write-Host "A megnyíló MySQL-konzolablakot ne zárd be."
        exit 0
    }
    if ($serverProcess.HasExited) {
        throw "Az XAMPP MySQL indítófolyamata leállt. Ellenőrizd a D:\xampp\mysql\data mappában lévő naplókat."
    }
}

throw "A MySQL/MariaDB 30 másodpercen belül nem indult el. Ellenőrizd az XAMPP naplóit."
