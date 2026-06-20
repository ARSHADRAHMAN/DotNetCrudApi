using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;

namespace DotNetCrudApi.Services.Cloud
{
    public class AzureCloudService : IAzureCloudService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly ServiceBusClient _serviceBusClient;
        private readonly DurableTaskClient _durableTaskClient;
        private readonly HttpClient _httpClient;
        private readonly ILogger<AzureCloudService> _logger;

        public AzureCloudService(
            BlobServiceClient blobServiceClient,
            ServiceBusClient serviceBusClient,
            DurableTaskClient durableTaskClient,
            HttpClient httpClient,
            ILogger<AzureCloudService> logger)
        {
            _blobServiceClient = blobServiceClient;
            _serviceBusClient = serviceBusClient;
            _durableTaskClient = durableTaskClient;
            _httpClient = httpClient;
            _logger = logger;
        }

        // Azure Blob Storage
        public async Task UploadBlobAsync(string containerName, string blobName, Stream content, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Uploading blob {BlobName} to container {ContainerName}", blobName, containerName);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            
            var blobClient = containerClient.GetBlobClient(blobName);
            await blobClient.UploadAsync(content, overwrite: true, cancellationToken: cancellationToken);
        }

        public async Task<Stream> DownloadBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Downloading blob {BlobName} from container {ContainerName}", blobName, containerName);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            
            var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);
            return response.Value.Content;
        }

        public async Task DeleteBlobAsync(string containerName, string blobName, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deleting blob {BlobName} from container {ContainerName}", blobName, containerName);
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            
            await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }

        // Azure Service Bus
        public async Task SendQueueMessageAsync(string queueName, string messageBody, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Sending message to Azure Service Bus Queue: {QueueName}", queueName);
            await using var sender = _serviceBusClient.CreateSender(queueName);
            var message = new ServiceBusMessage(messageBody);
            await sender.SendMessageAsync(message, cancellationToken);
        }

        public async Task PublishTopicMessageAsync(string topicName, string messageBody, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Publishing message to Azure Service Bus Topic: {TopicName}", topicName);
            await using var sender = _serviceBusClient.CreateSender(topicName);
            var message = new ServiceBusMessage(messageBody);
            await sender.SendMessageAsync(message, cancellationToken);
        }

        // Azure Functions (HTTP Trigger)
        public async Task<string> InvokeFunctionAsync(string functionUrl, string payload, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Invoking Azure Function at: {Url}", functionUrl);
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(functionUrl, content, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }

        // Azure Durable Functions Client
        public async Task<string> StartDurableOrchestrationAsync(string orchestratorName, object input, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Starting Durable Function orchestration: {OrchestratorName}", orchestratorName);
            var instanceId = await _durableTaskClient.ScheduleNewOrchestrationInstanceAsync(orchestratorName, input, cancellation: cancellationToken);
            _logger.LogInformation("Durable Function orchestration started with ID: {InstanceId}", instanceId);
            return instanceId;
        }

        public async Task<string?> GetDurableOrchestrationStatusAsync(string instanceId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Getting status of Durable Function instance: {InstanceId}", instanceId);
            var metadata = await _durableTaskClient.GetInstanceAsync(instanceId, getInputsAndOutputs: false, cancellationToken);
            if (metadata == null)
            {
                _logger.LogWarning("Orchestration instance metadata not found for ID: {InstanceId}", instanceId);
                return null;
            }
            return metadata.RuntimeStatus.ToString();
        }
    }
}
