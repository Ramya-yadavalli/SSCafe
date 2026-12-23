
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

var tableNames = new[]
{
    "SSCafe-Users",
    "SSCafe-Roles",
    "SSCafe-UserRoles",
    "SSCafe-Abouts",
    "SSCafe-AboutFeatures",
    "SSCafe-Menus",
    "SSCafe-HeroBanners",
    "SSCafe-Reviews",
    "SSCafe-BookATables"
};

try
{
    using var dynamoDb =
        new AmazonDynamoDBClient(RegionEndpoint.APSoutheast2);

    int totalItems = 0;
    bool allTablesVerified = true;

    Console.WriteLine("SSCAFE DYNAMODB POST-MIGRATION AUDIT");
    Console.WriteLine("-----------------------------------------------");

    Console.WriteLine(
        $"{"DynamoDB Table",-25} {"Items",-10} {"Status"}");

    foreach (string tableName in tableNames)
    {
        long itemCount = 0;

        Dictionary<string, AttributeValue>? lastKey = null;

        do
        {
            var response = await dynamoDb.ScanAsync(
                new ScanRequest
                {
                    TableName = tableName,
                    Select = Select.COUNT,
                    ExclusiveStartKey = lastKey
                });

            itemCount += response.Count ?? 0;

            lastKey = response.LastEvaluatedKey;

        } while (lastKey != null && lastKey.Count > 0);

        totalItems += (int)itemCount;

        string status = itemCount > 0 ? "PASS" : "CHECK";

        if (itemCount == 0)
        {
            allTablesVerified = false;
        }

        Console.WriteLine(
            $"{tableName,-25} {itemCount,-10} {status}");
    }

    Console.WriteLine("-----------------------------------------------");
    Console.WriteLine($"Total DynamoDB items: {totalItems}");

    if (totalItems == 21 && allTablesVerified)
    {
        Console.WriteLine(
            "RESULT: All 21 records are present.");
    }
    else
    {
        Console.WriteLine(
            "RESULT: Item count mismatch. Investigate before proceeding.");
    }
}
catch (Exception ex)
{
    Console.WriteLine("\nVERIFICATION FAILED!");
    Console.WriteLine($"Error: {ex.Message}");
}
