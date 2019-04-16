param
(
    [String]$url,
    [int]$delay_in_seconds = 5,
    [int]$timeout_in_seconds = 300,
    [regex]$regex = [regex]"(?<=Current Version - )([\d\.])+"
)

if (([string]::IsNullOrEmpty($url))) {
    $url = "https://qaintman.certent.com/"    
    Write-Warning "Url param is empty. Using default value: $($url)"
}

$web_client = New-Object System.Net.WebClient
$start_time = Get-Date
$end_time = $start_time.AddSeconds($timeout_in_seconds)

[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls + [Net.SecurityProtocolType]::Tls12

while ($true) {
    try { 
        Write-Host "Downloading: $($url)"
        $page_source = $web_client.DownloadString($url)
        Write-Host "Downloaded size: $($page_source.length)"
        $current_version = $regex.Match($page_source).Value
        if ([string]::IsNullOrEmpty($current_version)) {
            throw [System.InvalidOperationException] "Current Version not found. Pattern: $($regex)" 
        }
        break
    }
    catch {
        Write-Host $_.Exception.Message
        if ((Get-Date) -lt $end_time) {        
            Write-Host "Will try again in $($delay_in_seconds) seconds"
            Start-Sleep -s $delay_in_seconds
            continue
        }
        Write-Host "Timeout after $($timeout_in_seconds) seconds"
        throw
    }
}

Write-Host "Current Version: $($current_version)"
Write-Host "##vso[task.setvariable variable=CurrentVersion;issecret=false;]$($current_version)"