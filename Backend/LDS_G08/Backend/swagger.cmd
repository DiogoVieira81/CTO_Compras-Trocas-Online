@echo off
dotnet tool restore
swagger tofile --output "%~1" "%~2" "%~3"