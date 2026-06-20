using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda;
using Amazon.Lambda.Model;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using Amazon.CloudWatchLogs;
using Amazon.CloudWatchLogs.Model;
using Microsoft.Extensions.Logging;

namespace DotNetCrudApi.Services.Cloud
{
    public class AwsCloudService : IAwsCloudService
    {
        private readonly IAmazonLambda _lambdaClient;
        private readonly IAmazonSimpleSystemsManagement _ssmClient;
        private readonly IAmazonS3 _s3Client;
        private readonly IAmazonDynamoDB _dynamoDbClient;
        private readonly IAmazonCloudWatchLogs _cloudWatchClient;
        private readonly ILogger<AwsCloudService> _logger;

        public AwsCloudService(
            IAmazonLambda lambdaClient,
            IAmazonSimpleSystemsManagement ssmClient,
            IAmazonS3 s3Client,
            IAmazonDynamoDB dynamoDbClient,
            IAmazonCloudWatchLogs cloudWatchClient,
            ILogger<AwsCloudService> logger)
        {
            _lambdaClient = lambdaClient;
            _ssmClient = ssmClient;
            _s3Client = s3Client;
            _dynamoDbClient = dynamoDbClient;
            _cloudWatchClient = cloudWatchClient;
            _logger = logger;
        }

        // AWS Lambda
        public async Task<string> InvokeLambdaAsync(string functionName, string payload, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Invoking Lambda function: {FunctionName}", functionName);
            var request = new InvokeRequest
            {
                FunctionName = functionName,
                Payload = payload
            };

            var response = await _lambdaClient.InvokeAsync(request, cancellationToken);
            using var reader = new StreamReader(response.Payload);
            var result = await reader.ReadToEndAsync(cancellationToken);
            return result;
        }

        // AWS SSM Parameter Store
        public async Task<string?> GetParameterAsync(string parameterName, bool isSecure = false, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Getting parameter {ParameterName} from SSM", parameterName);
            try
            {
                var request = new GetParameterRequest
                {
                    Name = parameterName,
                    WithDecryption = isSecure
                };
                var response = await _ssmClient.GetParameterAsync(request, cancellationToken);
                return response.Parameter.Value;
            }
            catch (ParameterNotFoundException)
            {
                _logger.LogWarning("SSM Parameter {ParameterName} not found", parameterName);
                return null;
            }
        }

        public async Task PutParameterAsync(string parameterName, string value, bool isSecure = false, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Putting parameter {ParameterName} in SSM", parameterName);
            var request = new PutParameterRequest
            {
                Name = parameterName,
                Value = value,
                Type = isSecure ? ParameterType.SecureString : ParameterType.String,
                Overwrite = true
            };
            await _ssmClient.PutParameterAsync(request, cancellationToken);
        }

        // AWS S3
        public async Task UploadFileAsync(string bucketName, string key, Stream fileStream, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Uploading file to S3: {BucketName}/{Key}", bucketName, key);
            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = fileStream
            };
            await _s3Client.PutObjectAsync(request, cancellationToken);
        }

        public async Task<Stream> DownloadFileAsync(string bucketName, string key, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Downloading file from S3: {BucketName}/{Key}", bucketName, key);
            var request = new GetObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };
            var response = await _s3Client.GetObjectAsync(request, cancellationToken);
            return response.ResponseStream;
        }

        public async Task DeleteFileAsync(string bucketName, string key, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting file from S3: {BucketName}/{Key}", bucketName, key);
            var request = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };
            await _s3Client.DeleteObjectAsync(request, cancellationToken);
        }

        // AWS DynamoDB
        public async Task PutItemAsync(string tableName, Dictionary<string, AttributeValue> item, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Putting item in DynamoDB table: {TableName}", tableName);
            var request = new PutItemRequest
            {
                TableName = tableName,
                Item = item
            };
            await _dynamoDbClient.PutItemAsync(request, cancellationToken);
        }

        public async Task<Dictionary<string, AttributeValue>?> GetItemAsync(string tableName, Dictionary<string, AttributeValue> key, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Getting item from DynamoDB table: {TableName}", tableName);
            var request = new GetItemRequest
            {
                TableName = tableName,
                Key = key
            };
            var response = await _dynamoDbClient.GetItemAsync(request, cancellationToken);
            return response.IsItemSet ? response.Item : null;
        }

        public async Task DeleteItemAsync(string tableName, Dictionary<string, AttributeValue> key, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting item from DynamoDB table: {TableName}", tableName);
            var request = new DeleteItemRequest
            {
                TableName = tableName,
                Key = key
            };
            await _dynamoDbClient.DeleteItemAsync(request, cancellationToken);
        }

        // AWS CloudWatch Logs
        public async Task LogToCloudWatchAsync(string logGroupName, string logStreamName, string message, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Logging message to CloudWatch logs: Group {LogGroup}, Stream {LogStream}", logGroupName, logStreamName);
            try
            {
                var streams = await _cloudWatchClient.DescribeLogStreamsAsync(new DescribeLogStreamsRequest
                {
                    LogGroupName = logGroupName,
                    LogStreamNamePrefix = logStreamName
                }, cancellationToken);

                string? sequenceToken = null;
                if (streams.LogStreams.Count > 0)
                {
                    sequenceToken = streams.LogStreams[0].UploadSequenceToken;
                }
                else
                {
                    await _cloudWatchClient.CreateLogStreamAsync(new CreateLogStreamRequest
                    {
                        LogGroupName = logGroupName,
                        LogStreamName = logStreamName
                    }, cancellationToken);
                }

                var logEvents = new List<InputLogEvent>
                {
                    new InputLogEvent
                    {
                        Message = message,
                        Timestamp = System.DateTime.UtcNow
                    }
                };

                var putRequest = new PutLogEventsRequest
                {
                    LogGroupName = logGroupName,
                    LogStreamName = logStreamName,
                    LogEvents = logEvents,
                    SequenceToken = sequenceToken
                };

                await _cloudWatchClient.PutLogEventsAsync(putRequest, cancellationToken);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Failed to log to CloudWatch");
                throw;
            }
        }
    }
}
