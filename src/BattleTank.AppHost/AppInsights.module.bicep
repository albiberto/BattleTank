@description('The location for the resource(s) to be deployed.')
param location string = resourceGroup().location

param applicationType string = 'web'

param kind string = 'web'

resource law_AppInsights 'Microsoft.OperationalInsights/workspaces@2025-02-01' = {
  name: take('lawAppInsights-${uniqueString(resourceGroup().id)}', 63)
  location: location
  properties: {
    sku: {
      name: 'PerGB2018'
    }
  }
  tags: {
    'aspire-resource-name': 'law_AppInsights'
  }
}

resource AppInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: take('AppInsights-${uniqueString(resourceGroup().id)}', 260)
  kind: kind
  location: location
  properties: {
    Application_Type: applicationType
    WorkspaceResourceId: law_AppInsights.id
  }
  tags: {
    'aspire-resource-name': 'AppInsights'
  }
}

output appInsightsConnectionString string = AppInsights.properties.ConnectionString

output name string = AppInsights.name