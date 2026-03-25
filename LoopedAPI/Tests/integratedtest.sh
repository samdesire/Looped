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

json_auth_output=$(curl http://localhost:5146/api/Auth \
  --request GET \
  --header "Authorization: Bearer $ACCESS_TOKEN")

echo "Authorization Output: $json_auth_output"

json_refresh_token_output=$(curl http://localhost:5146/api/Auth/refresh-token \
  --request POST \
  --header 'Content-Type: application/json' \
  --data "{
  \"userId\": \"019d1bd1-f722-7f4b-9b0b-4757275d76c9\",
  \"refreshToken\": \"$REFRESH_TOKEN\"
}")

NEW_ACCESS_TOKEN=$(echo "$json_refresh_token_output" | jq -r '.accessToken')
NEW_REFRESH_TOKEN=$(echo "$json_refresh_token_output" | jq -r '.refreshToken')

echo "New Access Token: $NEW_ACCESS_TOKEN"
echo "New Refresh Token: $NEW_REFRESH_TOKEN"
