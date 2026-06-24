#!/bin/bash
cd "$(dirname "$0")" || exit 1

open -a Docker
( sleep 20 && open http://localhost:8080 ) &
docker compose up --build
