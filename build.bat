@echo off
setlocal
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set WPF=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF

if not exist "%CSC%" (
    echo [ERROR] .NET Framework 4.x csc.exe not found at %CSC%
    exit /b 1
)

if not exist "%~dp0dist" mkdir "%~dp0dist"

"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /utf8output ^
    /out:"%~dp0dist\RightClickStudio.exe" ^
    /r:"%WPF%\PresentationFramework.dll" ^
    /r:"%WPF%\PresentationCore.dll" ^
    /r:"%WPF%\WindowsBase.dll" ^
    /r:"System.Xaml.dll" ^
    /r:"System.Xml.dll" ^
    /r:"System.Windows.Forms.dll" ^
    /r:"System.Drawing.dll" ^
    /r:"System.Web.Extensions.dll" ^
    "%~dp0src\Models.cs" ^
    "%~dp0src\Localization.cs" ^
    "%~dp0src\ThemePresets.cs" ^
    "%~dp0src\RegistryScanner.cs" ^
    "%~dp0src\NilesoftEngine.cs" ^
    "%~dp0src\Dialogs.cs" ^
    "%~dp0src\MainWindow.cs" ^
    "%~dp0src\Program.cs"

if %ERRORLEVEL% neq 0 (
    echo [FAILED] Build exited with code %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)

echo [OK] Built %~dp0dist\RightClickStudio.exe
exit /b 0
