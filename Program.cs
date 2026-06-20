using Amazon.CloudWatchLogs;
using Amazon.DynamoDBv2;
using Amazon.Extensions.NETCore.Setup;
using Amazon.Lambda;
using Amazon.S3;
using Amazon.SimpleSystemsManagement;
using DotNetCrudApi.Data;
using DotNetCrudApi.Services;
using DotNetCrudApi.Services.Cloud;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region Controllers

builder.Services.AddControllers();

#endregion

#region Database

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(
builder.Configuration.GetConnectionString("DefaultConnection")));

#endregion

#region Repository Layer

builder.Services.AddScoped<IProductRepository, ProductRepository>();

#endregion

#region Business Layer

builder.Services.AddScoped<IProductService, ProductService>();

#endregion

#region AWS Services

builder.Services.AddDefaultAWSOptions(
builder.Configuration.GetAWSOptions());

builder.Services.AddAWSService<IAmazonLambda>();
builder.Services.AddAWSService<IAmazonSimpleSystemsManagement>();
builder.Services.AddAWSService<IAmazonS3>();
builder.Services.AddAWSService<IAmazonDynamoDB>();
builder.Services.AddAWSService<IAmazonCloudWatchLogs>();

builder.Services.AddScoped<IAwsCloudService, AwsCloudService>();

#endregion

#region Azure Services

builder.Services.AddScoped<IAzureCloudService, AzureCloudService>();

#endregion

#region API Documentation

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion

#region Health Checks

builder.Services.AddHealthChecks();

#endregion

#region CORS

builder.Services.AddCors(options =>
{
options.AddPolicy("AllowAll", policy =>
{
policy
.AllowAnyOrigin()
.AllowAnyHeader()
.AllowAnyMethod();
});
});

#endregion

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

#endregion

app.Run();
