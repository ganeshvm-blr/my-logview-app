@echo off
setlocal enabledelayedexpansion

echo Finding C# compiler (csc.exe)...

set "CSC_PATH="
for %%D in (C:\Windows\Microsoft.NET\Framework64 C:\Windows\Microsoft.NET\Framework) do (
    if exist "%%D\v4.0.30319\csc.exe" (
        set "CSC_PATH=%%D\v4.0.30319\csc.exe"
        goto :FOUND
    )
)

:FOUND
if "%CSC_PATH%"=="" (
    echo [ERROR] C# Compiler csc.exe was not found. Please ensure .NET Framework is installed.
    exit /b 1
)

echo Found compiler: %CSC_PATH%
echo Compiling Launcher...

"%CSC_PATH%" /target:winexe /out:LogViewer.exe src\Launcher.cs

if %errorlevel% equ 0 (
    echo [SUCCESS] Compilation completed! Created LogViewer.exe
) else (
    echo [ERROR] Compilation failed.
    exit /b %errorlevel%
)
