# Outputs numbers of tests by area
# Usage:
# 1) Rebuild the solution
# 2) Replace the path below with the correct path to vstest.console.exe
# 3) Execute this script

$TestListPath = "$PSScriptRoot\..\bin\Debug\TestsList.txt"
$VstestConsoleExe = "${Env:ProgramFiles(x86)}\Microsoft Visual Studio\2017\Enterprise\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
$TestDll = "$PSScriptRoot\..\bin\Debug\EM.Tests.UI.dll"

$Areas = 
"EM.Tests.UI.Admin.Communications", 
"EM.Tests.UI.Admin.Grants", 
"EM.Tests.UI.Admin.Participants", 
"EM.Tests.UI.Admin.Status", 
"EM.Tests.UI.Admin.Transactions", 
"EM.Tests.UI.Admin.Transactions.OptionTransactions", 
"EM.Tests.UI.Admin.Transactions.RestrictedTransactions", 
"EM.Tests.UI.Admin.Transactions.TaxPayment", 
"EM.Tests.UI.Admin.Transactions.Taxes", 
"EM.Tests.UI.Api", 
"EM.Tests.UI.Baml", 
"EM.Tests.UI.Espp", 
"EM.Tests.UI.Misc", 
"EM.Tests.UI.Misc.CompanySpecific", 
"EM.Tests.UI.Misc.TemporaryCompany", 
"EM.Tests.UI.Portal", 
"EM.Tests.UI.Reports", 
"EM.Tests.UI.Roles", 
"EM.Tests.UI.SelfTest", 
"EM.Tests.UI.Settings.Accounting", 
"EM.Tests.UI.Settings.Company", 
"EM.Tests.UI.Settings.Plans", 
"EM.Tests.UI.Settings.Securities", 
"EM.Tests.UI.Settings.Utilities"

& "$VstestConsoleExe" /ListFullyQualifiedTests:"$TestDll" /ListTestsTargetPath:"$TestListPath"

$TestNames = Get-Content -Path "$TestListPath"

$AreaCounts = @{ }
$Areas | ForEach-Object {
    $Area = $_;
    $AreaCounts[$Area] = @($TestNames | Where-Object { $_ -like "$Area.*" }).Count
    Write-Host $Area $AreaCounts[$Area]
}

Write-Host 
Write-Host "Admin - Participants" $AreaCounts["EM.Tests.UI.Admin.Participants"]
Write-Host "Admin - Grants" $AreaCounts["EM.Tests.UI.Admin.Grants"]
Write-Host "Admin - Transactions" $AreaCounts["EM.Tests.UI.Admin.Transactions"]
Write-Host "Admin - Status" $AreaCounts["EM.Tests.UI.Admin.Status"]
Write-Host "Admin - Communications" $AreaCounts["EM.Tests.UI.Admin.Communications"]
Write-Host "Reports - Reports" $AreaCounts["EM.Tests.UI.Reports"]
Write-Host "Settings - Company" $AreaCounts["EM.Tests.UI.Settings.Company"]
Write-Host "Settings - Securities" $AreaCounts["EM.Tests.UI.Settings.Securities"]
Write-Host "Settings - Plans" $AreaCounts["EM.Tests.UI.Settings.Plans"]
Write-Host "Settings - Accounting" $AreaCounts["EM.Tests.UI.Settings.Accounting"]
Write-Host "Settings - Utilities" $AreaCounts["EM.Tests.UI.Settings.Utilities"]
Write-Host "Other - Ppt Portal" $AreaCounts["EM.Tests.UI.Portal"]
Write-Host "Other - Roles" $AreaCounts["EM.Tests.UI.Roles"]
Write-Host "Other - API" $AreaCounts["EM.Tests.UI.Api"]
Write-Host "Other - Misc" $AreaCounts["EM.Tests.UI.Misc"]
Write-Host "Other - ESPP" $AreaCounts["EM.Tests.UI.Espp"]
