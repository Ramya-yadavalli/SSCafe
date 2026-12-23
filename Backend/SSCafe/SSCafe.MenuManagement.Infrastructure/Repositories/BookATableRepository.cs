
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class BookATableRepository : IBookATable
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-BookATables";

        public BookATableRepository(DynamoDBContext context, DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task AddBookingAsync(BookATable booking)
        {
            booking.Id = await _idGenerator.GetNextIdAsync("BookATables");

            var item = new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { N = booking.Id.ToString(CultureInfo.InvariantCulture) },
                ["Name"] = new AttributeValue { S = booking.Name ?? string.Empty },
                ["Email"] = new AttributeValue { S = booking.Email ?? string.Empty },
                ["PhoneNumber"] = new AttributeValue { S = booking.PhoneNumber ?? string.Empty },
                ["Message"] = new AttributeValue { S = booking.Message ?? string.Empty }
            };

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = item,
                ConditionExpression = "attribute_not_exists(Id)"
            });
        }
    }
}
