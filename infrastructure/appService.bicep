// ============================================
// PARAMETERS - Values you pass when deploying
// ============================================

param appServicePlanName string = 'asp-cert-${uniqueString(resourceGroup().id)}'
param webAppName string = 'webapp-cert-${uniqueString(resourceGroup().id)}'
param location string = resourceGroup().location
param sku string = 'F1'

// ============================================
// RESOURCE 1: App Service Plan
// ============================================

resource appServicePlan 'Microsoft.Web/serverfarms@2022-03-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: sku
    tier: 'Free'
  }
  kind: 'linux'
  properties: {
    reserved: true
  }
}

// ============================================
// RESOURCE 2: Web App
// ============================================

resource webApp 'Microsoft.Web/sites@2022-03-01' = {
  name: webAppName
  location: location
  kind: 'app,linux'
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|6.0'
    }
  }
}

// ============================================
// OUTPUTS - What gets returned after deployment
// ============================================

output webAppHostName string = webApp.properties.defaultHostName
output appServicePlanName string = appServicePlan.name
