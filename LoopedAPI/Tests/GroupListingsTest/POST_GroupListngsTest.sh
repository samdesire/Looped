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

json_postlisting_output=$(curl http://localhost:5146/api/StudyGroupListing \
  --request POST \
  --header "Content-Type: application/json" \
  --header "Authorization: bearer $REFRESH_TOKEN" \
  --data '{
  "subjectName": "Calculus II",
  "courseCode": "MATH152",
  "title": "Quiz for integrals quiz",
  "description": "study for quiz on integrals next Thursday",
  "location": "ILSB233",
  "meetingTime": "2026-04-22T15:30:00Z"
}')

echo "New study group listing: $json_postlisting_output "
