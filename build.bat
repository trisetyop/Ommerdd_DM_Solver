@echo off
cd /d "%~dp0"
set VBC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\vbc.exe
if not exist "%VBC%" set VBC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\vbc.exe
"%VBC%" /nologo /target:winexe /win32icon:OmmerddDMSolver.ico /out:OmmerddDMSolver.exe /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll OmmerddDMSolver.vb
if errorlevel 1 (pause) else (start OmmerddDMSolver.exe)
