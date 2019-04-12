:: Running UI tests on the local machine
:: 1) Rebuild the solution with Release configuration
:: 2) Change the time zone to Pacific Time
:: 3) Replace the path below with the correct path to vstest.console.exe
:: 4) Run this bat file
"D:\Program Files (x86)\Microsoft Visual Studio\2017\Enterprise\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe" "..\bin\Release\EM.Tests.UI.dll" /Logger:trx /Settings:"..\qaintman.chrome.runsettings" /TestCaseFilter:"TestCategory!=ActiveBug&TestCategory!=SelfTest&TestCategory!=Unstable&TestCategory!=BamlOnly&TestCategory!=IE"