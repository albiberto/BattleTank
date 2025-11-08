@description('The location for the resource(s) to be deployed.')
param location string = resourceGroup().location

resource cosmos 'Microsoft.DocumentDB/databaseAccounts@2024-08-15' = {
  name: take('cosmos-${uniqueString(resourceGroup().id)}', 44)
  location: location
  properties: {
    locations: [
      {
        locationName: location
        failoverPriority: 0
      }
    ]
    capabilities: [
      {
        name: 'EnableServerless'
      }
    ]
    consistencyPolicy: {
      defaultConsistencyLevel: 'Session'
    }
    databaseAccountOfferType: 'Standard'
    disableLocalAuth: true
  }
  kind: 'GlobalDocumentDB'
  tags: {
    'aspire-resource-name': 'cosmos'
  }
}

resource battle_tank 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2024-08-15' = {
  name: 'battle-tank'
  location: location
  properties: {
    resource: {
      id: 'battle-tank'
    }
  }
  parent: cosmos
}

resource Players 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-08-15' = {
  name: 'Players'
  location: location
  properties: {
    resource: {
      id: 'Players'
      partitionKey: {
        paths: [
          '/Id'
        ]
        kind: 'Hash'
      }
    }
  }
  parent: battle_tank
}

resource Replays 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2024-08-15' = {
  name: 'Replays'
  location: location
  properties: {
    resource: {
      id: 'Replays'
      partitionKey: {
        paths: [
          '/Id'
        ]
        kind: 'Hash'
      }
    }
  }
  parent: battle_tank
}

output connectionString string = cosmos.properties.documentEndpoint

output name string = cosmos.name