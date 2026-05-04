#!/bin/bash

json_login_output=$(curl http://localhost:5146/api/Auth/login \
  --request POST \
  --header 'Content-Type: application/json' \
  --data '{
  "username": "peter",
  "password": "parker"
}')

ACCESS_TOKEN=$(echo "$json_login_output" | jq -r '.accessToken')
REFRESH_TOKEN=$(echo "$json_login_output" | jq -r '.refreshToken')

echo "Access Token: $ACCESS_TOKEN"
echo "Refresh Token: $REFRESH_TOKEN"

id=019db7c3-a5e1-7188-a0d2-e8957190d5b9

resp=$(curl -sS -w $'\n===HDR===\n%{header_json}' --header "Authorization: Bearer $ACCESS_TOKEN"  "http://localhost:5146/api/S\
tudyGroupListing/$id")
body=$(awk '/^===HDR===$/{exit} {print}' <<< "$resp" | jq -c .)
headers=$(awk 'f;/^===HDR===$/{f=1}' <<< "$resp" | jq -c .)

echo "response: $resp"
echo "body: $body"
echo "headers: $headers"
