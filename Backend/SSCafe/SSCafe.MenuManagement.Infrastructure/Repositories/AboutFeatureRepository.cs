
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutFeatureRepository : IAboutFeature
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-AboutFeatures";

        public AboutFeatureRepository(DynamoDBContext context, DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<List<AboutFeature>> GetAllAboutFeaturesAsync()
        {
            var features = new List<AboutFeature>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                });

                features.AddRange(response.Items.Select(MapToAboutFeature));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return features;
        }

        public async Task<AboutFeature?> GetAboutFeatureByIdAsync(int aboutFeatureId)
        {
            var response = await _dynamoDB.GetItemAsync(new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { N = aboutFeatureId.ToString(CultureInfo.InvariantCulture) }
                }
            });

            return response.Item == null || response.Item.Count == 0
                ? null
                : MapToAboutFeature(response.Item);
        }

        public async Task AddAboutFeatureAsync(AboutFeature aboutFeature)
        {
            aboutFeature.Id = await _idGenerator.GetNextIdAsync("AboutFeatures");

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(aboutFeature),
                ConditionExpression = "attribute_not_exists(Id)"
            });
        }

        public async Task UpdateAboutFeatureAsync(AboutFeature aboutFeature)
        {
            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(aboutFeature),
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        public async Task DeleteAboutFeatureAsync(int aboutFeatureId)
        {
            await _dynamoDB.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { N = aboutFeatureId.ToString(CultureInfo.InvariantCulture) }
                },
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        private static Dictionary<string, AttributeValue> MapToItem(AboutFeature feature)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { N = feature.Id.ToString(CultureInfo.InvariantCulture) },
                ["AboutId"] = new AttributeValue { N = feature.AboutId.ToString(CultureInfo.InvariantCulture) },
                ["ImagePath"] = new AttributeValue { S = feature.ImagePath ?? string.Empty },
                ["Title"] = new AttributeValue { S = feature.Title ?? string.Empty },
                ["Description"] = new AttributeValue { S = feature.Description ?? string.Empty }
            };
        }

        private static AboutFeature MapToAboutFeature(Dictionary<string, AttributeValue> item)
        {
            return new AboutFeature
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                AboutId = item.TryGetValue("AboutId", out var aboutId)
                    ? int.Parse(aboutId.N, CultureInfo.InvariantCulture)
                    : 0,
                ImagePath = item.TryGetValue("ImagePath", out var imagePath) ? imagePath.S : string.Empty,
                Title = item.TryGetValue("Title", out var title) ? title.S : string.Empty,
                Description = item.TryGetValue("Description", out var description) ? description.S : string.Empty
            };
        }
    }
}
