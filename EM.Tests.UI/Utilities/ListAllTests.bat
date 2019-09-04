:: Outputs the list of all UI tests
:: 1) Rebuild the solution
:: 2) Replace the path below with the correct path to vstest.console.exe
:: 3) Run this bat file
"C:\Program Files (x86)\Microsoft Visual Studio\2017\Enterprise\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe" /ListFullyQualifiedTests:"%~dp0\..\bin\Debug\EM.Tests.UI.dll" /ListTestsTargetPath:Tests.txt
