Param(
    [string]$Path
)

# Handle required params
if (!$Path) {
    Write-Output "Required Params: Path"
    exit 1
}

if (![System.IO.Directory]::Exists($Path)) {
    Write-Warning "Directory not found: $($Path)"
    exit 0;
}

$logFiles = Get-ChildItem -Path $Path -Recurse -Include *.log, *.log.* | Where-Object -FilterScript {$_.Length -le 100mb}

Write-Host "There are $($logFiles.Count) matching files in $($Path)"
if ($logFiles.Count -eq 0) {
    Write-Warning "No files to upload!"
    exit 0;
}

foreach ($file in $logFiles) {
    Write-Host "Uploading $($file.Length) Bytes file $($file)"
    Write-Host "##vso[task.uploadfile]$($file)"
}
