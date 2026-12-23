
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class HeroBannerRepository : IHeroBanner
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-HeroBanners";

        public HeroBannerRepository(DynamoDBContext context, DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<List<HeroBanner>> GetAllHeroBannersAsync()
        {
            var banners = new List<HeroBanner>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                });

                banners.AddRange(response.Items.Select(MapToHeroBanner));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return banners;
        }

        public async Task<HeroBanner?> GetHeroBannerByIdAsync(int heroBannerId)
        {
            var response = await _dynamoDB.GetItemAsync(new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { N = heroBannerId.ToString(CultureInfo.InvariantCulture) }
                }
            });

            return response.Item == null || response.Item.Count == 0
                ? null
                : MapToHeroBanner(response.Item);
        }

        public async Task AddHeroBannerAsync(HeroBanner heroBanner)
        {
            heroBanner.Id = await _idGenerator.GetNextIdAsync("HeroBanners");

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(heroBanner),
                ConditionExpression = "attribute_not_exists(Id)"
            });
        }

        public async Task UpdateHeroBannerAsync(HeroBanner heroBanner)
        {
            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(heroBanner),
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        public async Task DeleteHeroBannerAsync(int heroBannerId)
        {
            await _dynamoDB.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { N = heroBannerId.ToString(CultureInfo.InvariantCulture) }
                },
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        private static Dictionary<string, AttributeValue> MapToItem(HeroBanner banner)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { N = banner.Id.ToString(CultureInfo.InvariantCulture) },
                ["Title"] = new AttributeValue { S = banner.Title ?? string.Empty },
                ["Description"] = new AttributeValue { S = banner.Description ?? string.Empty },
                ["BgImagePath"] = new AttributeValue { S = banner.BgImagePath ?? string.Empty },
                ["ImagePath1"] = new AttributeValue { S = banner.ImagePath1 ?? string.Empty },
                ["ImagePath2"] = new AttributeValue { S = banner.ImagePath2 ?? string.Empty },
                ["ImagePath3"] = new AttributeValue { S = banner.ImagePath3 ?? string.Empty }
            };
        }

        private static HeroBanner MapToHeroBanner(Dictionary<string, AttributeValue> item)
        {
            return new HeroBanner
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                Title = item.TryGetValue("Title", out var title) ? title.S : string.Empty,
                Description = item.TryGetValue("Description", out var description) ? description.S : string.Empty,
                BgImagePath = item.TryGetValue("BgImagePath", out var bgImagePath) ? bgImagePath.S : string.Empty,
                ImagePath1 = item.TryGetValue("ImagePath1", out var imagePath1) ? imagePath1.S : string.Empty,
                ImagePath2 = item.TryGetValue("ImagePath2", out var imagePath2) ? imagePath2.S : string.Empty,
                ImagePath3 = item.TryGetValue("ImagePath3", out var imagePath3) ? imagePath3.S : string.Empty
            };
        }
    }
}
