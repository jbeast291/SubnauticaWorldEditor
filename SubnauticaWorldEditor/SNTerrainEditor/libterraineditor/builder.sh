#!/usr/bin/env sh

if [ "$1" = "--ci" ]; then
    cargo +stable run --locked --package terraineditor-builder -- "$@"
else
    cargo +stable run --package terraineditor-builder -- "$@"
fi
