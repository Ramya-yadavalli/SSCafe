
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.DynamoDB;
using System.Globalization;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class ReviewRepository : IReview
    {
        private readonly IAmazonDynamoDB _dynamoDB;
        private readonly DynamoDBIdGenerator _idGenerator;

        private const string TableName = "SSCafe-Reviews";

        public ReviewRepository(DynamoDBContext context, DynamoDBIdGenerator idGenerator)
        {
            _dynamoDB = context.Client;
            _idGenerator = idGenerator;
        }

        public async Task<List<Review>> GetAllReviewsAsync()
        {
            var reviews = new List<Review>();
            Dictionary<string, AttributeValue>? lastKey = null;

            do
            {
                var response = await _dynamoDB.ScanAsync(new ScanRequest
                {
                    TableName = TableName,
                    ExclusiveStartKey = lastKey
                });

                reviews.AddRange(response.Items.Select(MapToReview));
                lastKey = response.LastEvaluatedKey;

            } while (lastKey != null && lastKey.Count > 0);

            return reviews;
        }

        public async Task<Review?> GetReviewByIdAsync(int reviewId)
        {
            var response = await _dynamoDB.GetItemAsync(new GetItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { N = reviewId.ToString(CultureInfo.InvariantCulture) }
                }
            });

            return response.Item == null || response.Item.Count == 0
                ? null
                : MapToReview(response.Item);
        }

        public async Task AddReviewAsync(Review review)
        {
            review.Id = await _idGenerator.GetNextIdAsync("Reviews");

            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(review),
                ConditionExpression = "attribute_not_exists(Id)"
            });
        }

        public async Task UpdateReviewAsync(Review review)
        {
            await _dynamoDB.PutItemAsync(new PutItemRequest
            {
                TableName = TableName,
                Item = MapToItem(review),
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        public async Task DeleteReviewAsync(int reviewId)
        {
            await _dynamoDB.DeleteItemAsync(new DeleteItemRequest
            {
                TableName = TableName,
                Key = new Dictionary<string, AttributeValue>
                {
                    ["Id"] = new AttributeValue { N = reviewId.ToString(CultureInfo.InvariantCulture) }
                },
                ConditionExpression = "attribute_exists(Id)"
            });
        }

        private static Dictionary<string, AttributeValue> MapToItem(Review review)
        {
            return new Dictionary<string, AttributeValue>
            {
                ["Id"] = new AttributeValue { N = review.Id.ToString(CultureInfo.InvariantCulture) },
                ["UserName"] = new AttributeValue { S = review.UserName ?? string.Empty },
                ["UserImagePath"] = new AttributeValue { S = review.UserImagePath ?? string.Empty },
                ["Comment"] = new AttributeValue { S = review.Comment ?? string.Empty },
                ["Rating"] = new AttributeValue { N = review.Rating.ToString(CultureInfo.InvariantCulture) }
            };
        }

        private static Review MapToReview(Dictionary<string, AttributeValue> item)
        {
            return new Review
            {
                Id = int.Parse(item["Id"].N, CultureInfo.InvariantCulture),
                UserName = item.TryGetValue("UserName", out var userName) ? userName.S : string.Empty,
                UserImagePath = item.TryGetValue("UserImagePath", out var userImagePath) ? userImagePath.S : string.Empty,
                Comment = item.TryGetValue("Comment", out var comment) ? comment.S : string.Empty,
                Rating = item.TryGetValue("Rating", out var rating)
                    ? int.Parse(rating.N, CultureInfo.InvariantCulture)
                    : 0
            };
        }
    }
}
