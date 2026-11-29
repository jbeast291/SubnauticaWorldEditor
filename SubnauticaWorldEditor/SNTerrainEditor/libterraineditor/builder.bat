@echo off

if "%~1"=="--ci" (
    cargo +stable run --locked --package terraineditor-builder -- %*
) else (
    cargo +stable run --package terraineditor-builder -- %*
)
