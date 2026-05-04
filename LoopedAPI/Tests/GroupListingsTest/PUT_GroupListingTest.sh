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

id=019db7c3-a5d4-74a3-a488-66aebd54a30a

json_putlisting_output=$(curl http://localhost:5146/api/StudyGroupListing/"$id" \
  --request PUT \
  --header 'Content-Type: application/json' \
  --header "Authorization: Bearer $REFRESH_TOKEN" \
  --data '{
  "subjectName": "Calculus III",
  "courseCode": "MATH251",
  "title": "Quiz on multiveriables",
  "description": "study for quiz on multivariables next Thrusday",
  "location": "ITE233",
  "meetingTime": "2026-04-22T15:30:00.0000000Z"
}')

echo "$json_putlisting_output"
