# Restart the script with administrator privileges (unless already running as administrator)
if (!([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) { Start-Process powershell.exe "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`"" -Verb RunAs; exit }

Restart-Computer -ComputerName "tfsqaauto1.easiadmin.local", "tfsqaauto2.easiadmin.local", "tfsqaauto4.easiadmin.local", "tfsqaauto5.easiadmin.local" -Force -Credential easiadmin\qaauto