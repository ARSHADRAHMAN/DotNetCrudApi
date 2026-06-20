using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DotNetCrudApi.Services.Cloud
{
    public interface IAzureCloudService
    {
        // Azure Blob Storage
        Task UploadBlobAsync(string containerName, string blobName, Stream content, CancellationToken cancellationToken = default);
        Task<Stream> DownloadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);
        Task DeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default);

        // Azure Service Bus
        Task SendQueueMessageAsync(string queueName, string messageBody, CancellationToken cancellationToken = default);
        Task PublishTopicMessageAsync(string topicName, string messageBody, CancellationToken cancellationToken = default);

        // Azure Functions
        Task<string> InvokeFunctionAsync(string functionUrl, string payload, CancellationToken cancellationToken = default);

        // Azure Durable Functions
        Task<string> StartDurableOrchestrationAsync(string orchestratorName, object input, CancellationToken cancellationToken = default);
        Task<string?> GetDurableOrchestrationStatusAsync(string instanceId, CancellationToken cancellationToken = default);
    }
}
