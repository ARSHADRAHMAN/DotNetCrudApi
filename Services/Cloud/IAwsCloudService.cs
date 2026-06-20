using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Amazon.DynamoDBv2.Model;

namespace DotNetCrudApi.Services.Cloud
{
    public interface IAwsCloudService
    {
        // AWS Lambda
        Task<string> InvokeLambdaAsync(string functionName, string payload, CancellationToken cancellationToken = default);

        // AWS SSM Parameter Store
        Task<string?> GetParameterAsync(string parameterName, bool isSecure = false, CancellationToken cancellationToken = default);
        Task PutParameterAsync(string parameterName, string value, bool isSecure = false, CancellationToken cancellationToken = default);

        // AWS S3
        Task UploadFileAsync(string bucketName, string key, Stream fileStream, CancellationToken cancellationToken = default);
        Task<Stream> DownloadFileAsync(string bucketName, string key, CancellationToken cancellationToken = default);
        Task DeleteFileAsync(string bucketName, string key, CancellationToken cancellationToken = default);

        // AWS DynamoDB
        Task PutItemAsync(string tableName, Dictionary<string, AttributeValue> item, CancellationToken cancellationToken = default);
        Task<Dictionary<string, AttributeValue>?> GetItemAsync(string tableName, Dictionary<string, AttributeValue> key, CancellationToken cancellationToken = default);
        Task DeleteItemAsync(string tableName, Dictionary<string, AttributeValue> key, CancellationToken cancellationToken = default);

        // AWS CloudWatch Logs
        Task LogToCloudWatchAsync(string logGroupName, string logStreamName, string message, CancellationToken cancellationToken = default);
    }
}
