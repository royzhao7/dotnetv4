// Copyright Amazon.com, Inc. or its affiliates. All Rights Reserved.
// SPDX-License-Identifier: Apache-2.0

// snippet-start:[DynamoDB.dotnetv4.HelloDynamoDB]

using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Extensions.NETCore.Setup;
using Amazon.Runtime;
using Amazon.Runtime.CredentialManagement;
using Microsoft.Extensions.DependencyInjection;


namespace DynamoDBActions;

/// <summary>
/// A simple example that demonstrates basic DynamoDB operations.
/// </summary>
public class HelloDynamoDB
{
    static AWSCredentials LoadSsoCredentials()
    {
        var chain = new CredentialProfileStoreChain();
        if (!chain.TryGetAWSCredentials("cn3036", out var credentials))
            throw new Exception("Failed to find the my-sso-profile profile");

        return credentials;
    }

    /// <summary>
    /// HelloDynamoDB lists the existing DynamoDB tables for the default user.
    /// </summary>
    /// <param name="args">Command line arguments</param>
    /// <returns>Async task.</returns>
    static async Task Main(string[] args)
    {

 
        // Set up dependency injection for Amazon DynamoDB.
        using var host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
            .ConfigureServices((_, services) =>
            {
                // Configure AWSOptions in code
                //var awsOptions = new AWSOptions
                //{
                //    Region = Amazon.RegionEndpoint.CNNorthWest1,
                //    Credentials = LoadSsoCredentials() // Your custom credentials loader
                //};

                //// Register AWSOptions
                //services.AddDefaultAWSOptions(awsOptions);

                // Register DynamoDB client
                services.AddAWSService<IAmazonDynamoDB>();
            })
            .Build();

        // Now the client is available for injection.
        var dynamoDbClient = host.Services.GetRequiredService<IAmazonDynamoDB>();

        try
        {
            var request = new ListTablesRequest();
            var tableNames = new List<string>();

            var paginatorForTables = dynamoDbClient.Paginators.ListTables(request);

            await foreach (var tableName in paginatorForTables.TableNames)
            {
                tableNames.Add(tableName);
            }

            Console.WriteLine("Welcome to the DynamoDB Hello Service example. " +
                              "\nLet's list your DynamoDB tables:");
            tableNames.ForEach(table =>
            {
                Console.WriteLine($"Table: {table}");
            });
        }
        catch (AmazonDynamoDBException ex)
        {
            Console.WriteLine($"An Amazon DynamoDB service error occurred while listing tables. {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while listing tables. {ex.Message}");
        }
    }
}

// snippet-end:[DynamoDB.dotnetv4.HelloDynamoDB]