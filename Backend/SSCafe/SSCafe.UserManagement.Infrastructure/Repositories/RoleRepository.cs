
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Domain.Entities;
using SSCafe.UserManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.UserManagement.Infrastructure.Repositories
{
    public class RoleRepository : IRole
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-Roles";

        public RoleRepository(
            DynamoDBContext context,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<Role?> GetRoleById(int id)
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
                : MapToRole(response.Item);
        }

        public async Task<List<Role>> GetAllRoles()
        {
            var roles = new List<Role>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                });

                roles.AddRange(response.Items.Select(MapToRole));
                lastKey = response.LastEvaluatedKey;
            }
            while (lastKey != null && lastKey.Count > 0);

            return roles;
        }

        public async Task AddRole(Role role)
        {
            role.Id = await _idGenerator.GetNextIdAsync("Roles");

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(role),
                ConditionExpression = "attribute_not_exists(Id)"
            });
        }

        public async Task UpdateRole(Role role)
        {
            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(role),
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        public async Task DeleteRole(int id)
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

        private static Dictionary<string, AttributeValue> MapToItem(Role role)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = role.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["Name"] = new AttributeValue
                {
                    S = role.Name ?? string.Empty
                }
            };
        }

        private static Role MapToRole(Dictionary<string, AttributeValue> item)
        {
            return new Role
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                Name = item.TryGetValue("Name", out var name)
                    ? name.S
                    : string.Empty
            };
        }
    }
}
