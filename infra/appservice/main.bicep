@description('Azure region for all resources.')
param location string = resourceGroup().location

@description('Deployment name prefix.')
param namePrefix string = 'projarch'

@description('Docker image for the Angular frontend container.')
param frontendImage string

@description('Docker image for the .NET API container.')
param apiImage string

@description('Linux App Service plan SKU.')
@allowed([
  'B1'
  'P0v3'
  'P1v3'
])
param appServiceSku string = 'B1'

@secure()
@description('Azure AD client ID for both frontend and backend app registrations.')
param azureAdClientId string

@description('Azure AD tenant ID.')
param azureAdTenantId string

@description('Azure AD application ID URI or audience for the API.')
param azureAdAudience string

@secure()
@description('Azure SQL connection string.')
param sqlConnectionString string

@description('MCP server base URL.')
param mcpBaseUrl string

@description('Frontend public URL.')
param frontendPublicUrl string

var planName = '${namePrefix}-plan'
var frontendAppName = '${namePrefix}-frontend'
var apiAppName = '${namePrefix}-api'

resource hostingPlan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: planName
  location: location
  sku: {
    name: appServiceSku
    tier: contains(['B1'], appServiceSku) ? 'Basic' : 'PremiumV3'
  }
  kind: 'linux'
  properties: {
    reserved: true
  }
}

resource apiApp 'Microsoft.Web/sites@2023-12-01' = {
  name: apiAppName
  location: location
  kind: 'app,linux,container'
  properties: {
    serverFarmId: hostingPlan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOCKER|${apiImage}'
      alwaysOn: true
      appSettings: [
        {
          name: 'WEBSITES_PORT'
          value: '8080'
        }
        {
          name: 'AzureAd__Instance'
          value: 'https://login.microsoftonline.com/'
        }
        {
          name: 'AzureAd__TenantId'
          value: azureAdTenantId
        }
        {
          name: 'AzureAd__ClientId'
          value: azureAdClientId
        }
        {
          name: 'AzureAd__Audience'
          value: azureAdAudience
        }
        {
          name: 'ConnectionStrings__SqlDatabase'
          value: sqlConnectionString
        }
        {
          name: 'SqlDatabase__InitializeSchemaOnStartup'
          value: 'false'
        }
        {
          name: 'McpServer__ServerName'
          value: 'Primary MCP Server'
        }
        {
          name: 'McpServer__BaseUrl'
          value: mcpBaseUrl
        }
        {
          name: 'McpServer__Enabled'
          value: 'true'
        }
      ]
    }
  }
}

resource frontendApp 'Microsoft.Web/sites@2023-12-01' = {
  name: frontendAppName
  location: location
  kind: 'app,linux,container'
  properties: {
    serverFarmId: hostingPlan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOCKER|${frontendImage}'
      alwaysOn: true
      appSettings: [
        {
          name: 'WEBSITES_PORT'
          value: '80'
        }
        {
          name: 'API_BASE_URL'
          value: 'https://${apiApp.properties.defaultHostName}'
        }
        {
          name: 'AZURE_AD_CLIENT_ID'
          value: azureAdClientId
        }
        {
          name: 'AZURE_AD_TENANT_ID'
          value: azureAdTenantId
        }
        {
          name: 'AZURE_AD_REDIRECT_URI'
          value: frontendPublicUrl
        }
        {
          name: 'AZURE_AD_POST_LOGOUT_REDIRECT_URI'
          value: frontendPublicUrl
        }
        {
          name: 'AZURE_AD_API_SCOPE'
          value: '${azureAdAudience}/access_as_user'
        }
      ]
    }
  }
}

output apiUrl string = 'https://${apiApp.properties.defaultHostName}'
output frontendUrl string = 'https://${frontendApp.properties.defaultHostName}'
