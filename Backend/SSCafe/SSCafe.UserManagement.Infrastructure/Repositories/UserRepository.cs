
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Domain.Entities;
using SSCafe.UserManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.UserManagement.Infrastructure.Repositories
{
    public class UserRepository : IUser
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-Users";

        public UserRepository(
            DynamoDBContext context,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<User?> GetUserById(int id)
        {
            var response = await _dynamoDB.GetItemAsync(new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = id.ToString(CultureInfo.InvariantCulture)
                    }
                }
            });

            return response.Item == null || response.Item.Count == 0
                ? null
                : MapToUser(response.Item);
        }

        public async Task<List<User>> GetAllUsers()
        {
            var users = new List<User>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                });

                users.AddRange(response.Items.Select(MapToUser));

                lastKey = response.LastEvaluatedKey;
            }
            while (lastKey != null && lastKey.Count > 0);

            return users;
        }

        public async Task AddUser(User user)
        {
            user.Id = await _idGenerator.GetNextIdAsync("Users");

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(user),
                ConditionExpression = "attribute_not_exists(Id)"
            });
        }

        public async Task UpdateUser(User user)
        {
            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(user),
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        public async Task DeleteUser(int id)
        {
            await _dynamoDB.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue
                    {
                        N = id.ToString(CultureInfo.InvariantCulture)
                    }
                }
            });
        }

        private static Dictionary<string, AttributeValue> MapToItem(User user)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = user.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["Name"] = new AttributeValue
                {
                    S = user.Name ?? string.Empty
                },
                ["Email"] = new AttributeValue
                {
                    S = user.Email ?? string.Empty
                },
                ["Password"] = new AttributeValue
                {
                    S = user.Password ?? string.Empty
                }
            };
        }

        private static User MapToUser(Dictionary<string, AttributeValue> item)
        {
            return new User
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),

                Name = item.TryGetValue("Name", out var name)
                    ? name.S
                    : string.Empty,

                Email = item.TryGetValue("Email", out var email)
                    ? email.S
                    : string.Empty,

                Password = item.TryGetValue("Password", out var password)
                    ? password.S
                    : string.Empty
            };
        }
    }
}
