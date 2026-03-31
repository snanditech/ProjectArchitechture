#!/bin/sh
set -eu

: "${API_BASE_URL:=https://localhost:8080}"
: "${AZURE_AD_CLIENT_ID:=00000000-0000-0000-0000-000000000000}"
: "${AZURE_AD_TENANT_ID:=common}"
: "${AZURE_AD_REDIRECT_URI:=http://localhost:4200}"
: "${AZURE_AD_POST_LOGOUT_REDIRECT_URI:=http://localhost:4200}"
: "${AZURE_AD_API_SCOPE:=api://00000000-0000-0000-0000-000000000000/access_as_user}"

envsubst '
${API_BASE_URL}
${AZURE_AD_CLIENT_ID}
${AZURE_AD_TENANT_ID}
${AZURE_AD_REDIRECT_URI}
${AZURE_AD_POST_LOGOUT_REDIRECT_URI}
${AZURE_AD_API_SCOPE}
' < /usr/share/nginx/html/assets/config/app-config.template.json > /usr/share/nginx/html/assets/config/app-config.json
