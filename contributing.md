# Contributing to DotNetCrudApi

Thank you for your interest in contributing to DotNetCrudApi! We welcome contributions of all kinds, including bug fixes, feature enhancements, documentation improvements, and testing.

## Table of Contents

* Getting Started
* Development Environment
* Project Structure
* Coding Standards
* Branching Strategy
* Commit Message Guidelines
* Pull Request Process
* Reporting Issues
* Feature Requests
* Security Vulnerabilities

---

## Getting Started

1. Fork the repository.
2. Clone your fork locally.

```bash
git clone https://github.com/your-username/DotNetCrudApi.git
cd DotNetCrudApi
```

3. Create a feature branch.

```bash
git checkout -b feature/my-new-feature
```

4. Make your changes.
5. Run tests and verify the application builds successfully.
6. Commit and push your changes.
7. Submit a Pull Request.

---

## Development Environment

### Prerequisites

* .NET 8 SDK or later
* SQL Server
* Visual Studio 2022 / VS Code
* Git

### Optional Cloud Dependencies

#### AWS

* AWS Account
* IAM Credentials
* S3
* Lambda
* DynamoDB
* Systems Manager Parameter Store
* CloudWatch Logs

#### Azure

* Azure Subscription
* Azure Storage Account
* Azure Service Bus
* Azure Functions
* Durable Functions

### Restore Dependencies

```bash
dotnet restore
```

### Build Project

```bash
dotnet build
```

### Run Project

```bash
dotnet run
```

### Apply Database Migrations

```bash
dotnet ef database update
```

---

## Project Structure

```text
DotNetCrudApi/
│
├── Controllers/
├── Data/
├── DTOs/
├── Entities/
├── Repositories/
├── Services/
│   ├── Business/
│   └── Cloud/
├── Migrations/
├── Middleware/
├── Extensions/
├── Program.cs
└── appsettings.json
```

### Architecture

The project follows a layered architecture:

```text
Controller
    ↓
Service Layer
    ↓
Repository Layer
    ↓
Entity Framework Core
    ↓
SQL Server
```

Cloud integrations are abstracted through dedicated service interfaces.

---

## Coding Standards

### General

* Follow C# naming conventions.
* Use meaningful variable and method names.
* Prefer asynchronous programming (`async/await`).
* Avoid hardcoded configuration values.
* Use dependency injection whenever possible.

### Formatting

Run formatting before committing:

```bash
dotnet format
```

### Nullable Reference Types

Enable and respect nullable reference types.

Example:

```csharp
public Task<string?> GetParameterAsync(string name);
```

### Logging

Use `ILogger<T>` instead of `Console.WriteLine`.

```csharp
_logger.LogInformation("Processing request");
```

### Error Handling

Use structured exception handling.

```csharp
try
{
    // operation
}
catch(Exception ex)
{
    _logger.LogError(ex, "Unexpected error");
    throw;
}
```

---

## Branching Strategy

### Main Branch

* `main` contains production-ready code.

### Feature Branches

```text
feature/add-s3-upload
feature/product-pagination
feature/azure-servicebus
```

### Bug Fix Branches

```text
fix/cloudwatch-sequence-token
fix/repository-null-check
```

---

## Commit Message Guidelines

Use clear and descriptive commit messages.

### Examples

```text
feat: add AWS S3 upload support

feat: implement Azure Service Bus publisher

fix: resolve DynamoDB null reference issue

docs: update README cloud setup guide

refactor: simplify repository implementation
```

### Recommended Prefixes

```text
feat
fix
docs
refactor
test
chore
build
ci
```

---

## Pull Request Process

Before submitting a Pull Request:

### Checklist

* [ ] Project builds successfully
* [ ] No compiler warnings introduced
* [ ] Code follows project conventions
* [ ] Documentation updated if necessary
* [ ] Tests added or updated
* [ ] Existing tests pass

### PR Description

Please include:

* Summary of changes
* Motivation
* Related issue number
* Screenshots (if applicable)
* Testing performed

Example:

```text
## Summary

Added Azure Blob Storage support.

## Changes

- Added AzureCloudService UploadBlobAsync
- Added BlobServiceClient registration
- Updated configuration documentation

## Testing

Verified upload/download functionality using Azure Storage Emulator.
```

---

## Reporting Issues

When creating an issue, please provide:

### Bug Report

* Expected behavior
* Actual behavior
* Steps to reproduce
* .NET version
* Operating system
* Relevant logs

### Example

```text
Steps:
1. Call POST /api/products
2. Submit payload
3. Receive HTTP 500

Expected:
Product created successfully.

Actual:
NullReferenceException thrown.
```

---

## Feature Requests

Feature requests are welcome.

Please include:

* Problem statement
* Proposed solution
* Alternatives considered
* Potential impact

---

## Security Vulnerabilities

Please do not report security vulnerabilities through public issues.

Instead, contact the maintainers privately with:

* Vulnerability description
* Reproduction steps
* Impact assessment
* Suggested remediation

---

## Testing

Run all tests before submitting changes.

```bash
dotnet test
```

For new features:

* Add unit tests where applicable.
* Add integration tests for API endpoints.
* Validate cloud integrations in a test environment.

---

## Documentation

Documentation contributions are encouraged.

Examples:

* API usage examples
* Cloud configuration guides
* Deployment instructions
* Architecture improvements

---

## Code of Conduct

By participating in this project, you agree to:

* Be respectful and constructive.
* Welcome newcomers.
* Focus on technical discussions.
* Provide helpful feedback.

---

Thank you for contributing to DotNetCrudApi and helping improve the project for the community.
