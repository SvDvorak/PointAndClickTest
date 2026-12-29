@echo off
rem Builds and starts the game. "play check" opens the window, mouse and sound test instead.
cd /d "%~dp0"
dotnet build src\Hulls -c Release -v quiet --nologo || (pause & exit /b 1)
start "" src\Hulls\bin\Release\net9.0\SeventyThreeHulls.exe %*
