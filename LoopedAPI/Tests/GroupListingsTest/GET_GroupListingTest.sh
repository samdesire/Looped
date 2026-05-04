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

json_getlistings_output=$(curl -s -w "\nHTTP_STATUS:%{http_code}" \
			       http://localhost:5146/api/StudyGroupListing \
 --request GET \
 --header "Authorization: Bearer $ACCESS_TOKEN")



echo "All Study Group Listings: $json_getlistings_output"
