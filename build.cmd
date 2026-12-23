@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework 4.x compiler not found.
  exit /b 1
)
if not exist bin mkdir bin
"%CSC%" /nologo /codepage:65001 /target:winexe /out:bin\TrayThemeSwitch.exe TrayThemeSwitch.cs
exit /b %errorlevel%
