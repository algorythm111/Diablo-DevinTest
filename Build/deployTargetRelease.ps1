Param(
   [string]$baseurl = "https://tfs.certent.com",
   [string]$user = "TFSAdminService",
   [string]$token = "bymv37fnje5bwwmdb6nhtclnlw7i6bljrmpz3lz6pqi6v3kglmsq",
   [string]$collection,
   [string]$projectName,
   [string]$releaseDefinitionName,
   [string]$env,
   [int]$waitTime = 60
)

# Handle required params
if (!$collection -or !$projectName -or !$releaseDefinitionName -or !$env) {
    Write-Output "Required Params: collection, projectName, releaseDefinitionName and env"
    exit 1
}

# default version number
$ver = "api-version=3.2-preview.1"

# Base64-encodes the Personal Access Token (PAT) appropriately
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes(("{0}:{1}" -f $user,$token)))

### Find release ID from releaseDefinition ###

# Enable TLS 1.0, 1.1, and 1.2
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls + [Net.SecurityProtocolType]::Tls11 + [Net.SecurityProtocolType]::Tls12

# Get release definition details
$ReleaseDefinitionsURL = "$baseurl/$collection/$projectName/_apis/Release/definitions?$ver"
$releaseDefinitionsResponse = Invoke-RestMethod -Method Get -Headers @{Authorization=("Basic {0}" -f $base64authinfo)} -ContentType application/json -Uri $ReleaseDefinitionsURL

# Find the release definition ID
Foreach ($i in $releaseDefinitionsResponse.value) {
  If ($releaseDefinitionName -eq $i.name) {
    $ReleaseDefinitionID = $i.id
    break
  }
}

# Get release definition summary
$ReleaseDefinitionsURL = "$baseurl/$collection/$projectName/_apis/Release/releases?definitionId=$($ReleaseDefinitionID)"
$releaseDefinitionsResponse = Invoke-RestMethod -Method Get -Headers @{Authorization=("Basic {0}" -f $base64authinfo)} -ContentType application/json -Uri $ReleaseDefinitionsURL

$ReleaseID = $releaseDefinitionsResponse.value[0].id

# Grab the latest release id
if (!$ReleaseID) {
  Write-Output "[ERROR] Could not locate release $releaseDefinitionName"
  exit 1
}

# Get details on release
$Releaseurl= "$baseurl/$collection/$projectName/_apis/Release/releases/$ReleaseID"
$releaseResponse = Invoke-RestMethod -Method Get -Headers @{Authorization=("Basic {0}" -f $base64authinfo)} -ContentType application/json -Uri $Releaseurl


# Get target environment details
Foreach ($i in $releaseResponse.environments) {
  If ($env -eq $i.name) {
    $environmentID = $i.id
    $definitionEnvironmentId = $i.definitionEnvironmentId
    break
  }
}

# Validate environment
if (!$environmentID) {
    Write-Output "[ERROR] Could not locate enviroment $env"
    exit 1
}

# Create the JSON body for the deployment:
$deploymentbody = @"
{"status": "inprogress"}
"@

# Find latest deployment for enviroment
$currentDeployments = "$baseurl/$collection/$projectName/_apis/release/deployments?latestAttemptsOnly=true&deploymentStatus=inprogress&definitionEnvironmentId=$definitionEnvironmentId&api-version=3.2-preview.1"
$deploymentResponse = Invoke-RestMethod -Method Get -Headers @{Authorization=("Basic {0}" -f $base64authinfo)} -ContentType application/json -Uri $currentDeployments

# Handle if a deployment is already in progress
if ($deploymentResponse.count -gt 0) {
  for($i=1; $i -le 5; $i++) {
    Write-Output "Deployment already in progress. Attempting again after 60 seconds."
    Start-Sleep -s $waitTime

    $deploymentResponse = Invoke-RestMethod -Method Get -Headers @{Authorization=("Basic {0}" -f $base64authinfo)} -ContentType application/json -Uri $currentDeployments
    if ($deploymentResponse.count -eq 0) { break }

    Write-Output "Attempting to deploy again."
  }

  if ($deploymentResponse.count -gt 0) {
    Write-Output "Failed twice. Aborting deployment."
    exit 1
  }
}

# Invoke the REST method to deploy the release:
try {
  $DeployUrl = "$baseurl/$collection/$projectName/_apis/release/releases/$releaseid/environments/"+$environmentID+"?$ver"
  $DeployRelease = Invoke-RestMethod -Method Patch -ContentType application/json -Uri $DeployUrl -Headers @{Authorization=("Basic {0}" -f $base64authinfo)} -Body $deploymentbody
  Write-Output "Finished Deployment"
}
catch [System.Net.WebException] {
  Write-Output "Deployment already in progress. Please try again later."
}
