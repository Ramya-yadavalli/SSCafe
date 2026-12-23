
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.DynamoDB
{
    public class DynamoDBIdGenerator
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private const string TableName = "SSCafe-Counters";

        public DynamoDBIdGenerator(DynamoDBContext context)
        {
            _dynamoDB = context.Client;
        }

        public async Task<int> GetNextIdAsync(string entity)
        {
            var response = await _dynamoDB.UpdateItemAsync(
                new UpdateItemRequest
                {
                    TableName = TableName,

                    Key = new Dictionary<string, AttributeValue>
                    {
                        ["Entity"] = new AttributeValue { S = entity }
                    },

                    UpdateExpression = "ADD CurrentValue :increment",

                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":increment"] = new AttributeValue { N = "1" }
                        },

                    ReturnValues = ReturnValue.UPDATED_NEW
                });

            var generatedId = int.Parse(
       response.Attributes["CurrentValue"].N,
       CultureInfo.InvariantCulture
   );

            Console.WriteLine(
                $"DynamoDB Counter: {entity}, Generated ID: {generatedId}"
            );

            return generatedId;
        }
    }
}
