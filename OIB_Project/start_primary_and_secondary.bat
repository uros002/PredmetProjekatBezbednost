@echo off
cd /d "%~dp0Service\bin\Debug"
start "" Service.exe primary
start "" Service.exe secondary