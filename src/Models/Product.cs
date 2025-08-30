using Amazon.DynamoDBv2.DataModel;

namespace EanToImageLambda.Models
{
    [DynamoDBTable("ProductImages")]
    public class Product
    {
        [DynamoDBHashKey]
        public string EAN { get; set; } = null!;

        [DynamoDBProperty]
        public string Name { get; set; } = null!;

        [DynamoDBProperty]
        public string ImageUrl { get; set; } = null!;

        [DynamoDBProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
