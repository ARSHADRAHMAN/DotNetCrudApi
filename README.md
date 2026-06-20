# DotNetCrudApi

A modern, high-performance .NET Web API built with architectural best practices, database persistence, and comprehensive integrations for both AWS and Azure cloud services.

## Key Features

### 1. EF Core CRUD Engine & Repository Pattern
* **Clean Architecture**: Decoupled design using DTO mappings, Repository pattern, and a dedicated Business Logic Layer.
* **SQL Server & EF Core**: Robust data persistence layer with automated migrations and seeded test data.
* **Full CRUD Operations**: Endpoints for GET (paged), POST, PUT, PATCH, and DELETE.

### 2. AWS SDK Integrations (`AwsCloudService`)
* **AWS Lambda**: Invoke remote lambda functions programmatically.
* **SSM Parameter Store**: Secure storage and retrieval of configuration parameters.
* **AWS S3**: Bucket management with stream-based file upload, download, and delete.
* **DynamoDB**: Direct interactions (Put, Get, Delete) with DynamoDB tables.
* **CloudWatch Logs**: Direct stream logging using the AWS CloudWatch logs client.

### 3. Azure SDK Integrations (`AzureCloudService`)
* **Blob Storage**: Secure blob operations (Upload, Download, Delete) with stream support.
* **Service Bus**: Publish/send messages to Azure Service Bus Queues and Topics.
* **Azure Functions**: HTTP-triggered client calls.
* **Durable Functions**: Orchestrate workflows by starting, querying, and checking status on Durable task instances.

### 4. Interactive OpenAPI Documentation
* Native OpenAPI specifications generation and support.
* Easily customizable endpoints visualization.
