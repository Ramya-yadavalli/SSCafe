
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Domain.Entities;
using SSCafe.UserManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.UserManagement.Infrastructure.Repositories
{
    public class UserRoleRepository : IUserRole
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-UserRoles";

        public UserRoleRepository(
            DynamoDBContext context,
            DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<UserRole?> GetUserRoleById(int id)
        {
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    FilterExpression = "Id = :id",
                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":id"] = new AttributeValue
                            {
                                N = id.ToString(CultureInfo.InvariantCulture)
                            }
                        },
                    ExclusiveStartKey = lastKey
                });

                var item = response.Items.FirstOrDefault();

                if (item != null)
                    return MapToUserRole(item);

                lastKey = response.LastEvaluatedKey;
            }
            while (lastKey != null && lastKey.Count > 0);

            return null;
        }

        public async Task<List<UserRole>> GetAllUserRoles()
        {
            var userRoles = new List<UserRole>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                });

                userRoles.AddRange(response.Items.Select(MapToUserRole));
                lastKey = response.LastEvaluatedKey;
            }
            while (lastKey != null && lastKey.Count > 0);

            return userRoles;
        }

        public async Task AddUserRole(UserRole userRole)
        {
            userRole.Id = await _idGenerator.GetNextIdAsync("UserRoles");

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(userRole),
                ConditionExpression =
                    "attribute_not_exists(UserId) AND attribute_not_exists(RoleId)"
            });
        }


        public async Task UpdateUserRole(UserRole userRole)
        {
            var existingUserRole = await GetUserRoleById(userRole.Id);

            if (existingUserRole == null)
            {
                throw new KeyNotFoundException(
                    $"UserRole with ID {userRole.Id} was not found.");
            }

            // If the composite key has not changed, update the existing item.
            if (existingUserRole.UserId == userRole.UserId &&
                existingUserRole.RoleId == userRole.RoleId)
            {
                await _dynamoDB.PutItemAsync(new PutItemRequest
                {
                    TableName = TableName,
                    Item = MapToItem(userRole),
                    ConditionExpression =
                        "attribute_exists(UserId) AND attribute_exists(RoleId)"
                });

                return;
            }

            // If the composite key changes, delete the old item
            // and insert the new item atomically.
            await _dynamoDB.TransactWriteItemsAsync(
                new TransactWriteItemsRequest
                {
                    TransactItems = new List<TransactWriteItem>
                    {
                new TransactWriteItem
                {
                    Delete = new Delete
                    {
                        TableName = TableName,
                        Key = new Dictionary<string, AttributeValue>
                        {
                            ["UserId"] = new AttributeValue
                            {
                                N = existingUserRole.UserId.ToString(
                                    CultureInfo.InvariantCulture)
                            },
                            ["RoleId"] = new AttributeValue
                            {
                                N = existingUserRole.RoleId.ToString(
                                    CultureInfo.InvariantCulture)
                            }
                        },
                        ConditionExpression = "Id = :id",
                        ExpressionAttributeValues =
                            new Dictionary<string, AttributeValue>
                            {
                                [":id"] = new AttributeValue
                                {
                                    N = userRole.Id.ToString(
                                        CultureInfo.InvariantCulture)
                                }
                            }
                    }
                },
                new TransactWriteItem
                {
                    Put = new Put
                    {
                        TableName = TableName,
                        Item = MapToItem(userRole),
                        ConditionExpression =
                            "attribute_not_exists(UserId) AND attribute_not_exists(RoleId)"
                    }
                }
                    }
                });
        }


        public async Task DeleteUserRole(int id)
        {
            var userRole = await GetUserRoleById(id);

            if (userRole == null)
                return;

            await _dynamoDB.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["UserId"] = new AttributeValue
                    {
                        N = userRole.UserId.ToString(CultureInfo.InvariantCulture)
                    },
                    ["RoleId"] = new AttributeValue
                    {
                        N = userRole.RoleId.ToString(CultureInfo.InvariantCulture)
                    }
                }
            });
        }

        private static Dictionary<string, AttributeValue> MapToItem(UserRole userRole)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue
                {
                    N = userRole.Id.ToString(CultureInfo.InvariantCulture)
                },
                ["UserId"] = new AttributeValue
                {
                    N = userRole.UserId.ToString(CultureInfo.InvariantCulture)
                },
                ["RoleId"] = new AttributeValue
                {
                    N = userRole.RoleId.ToString(CultureInfo.InvariantCulture)
                }
            };
        }

        private static UserRole MapToUserRole(Dictionary<string, AttributeValue> item)
        {
            return new UserRole
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                UserId = int.Parse(item["UserId"].N, CultureInfo.InvariantCulture),
                RoleId = int.Parse(item["RoleId"].N, CultureInfo.InvariantCulture)
            };
        }
    }
}
