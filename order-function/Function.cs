using Google.Cloud.Functions.Framework;
using System;
using System.IO;
using System.Threading.Tasks;
using Google.Cloud.Storage.V1;
using System.Text;
using Google.Events.Protobuf.Cloud.PubSub.V1;
using CloudNative.CloudEvents;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace order_function;

public class Function : ICloudEventFunction<MessagePublishedData>
{    
    private readonly ILogger<Function> _logger;
    // You Google Storage bucket name
    private const string bucketName = "sunny-readit-orders";

    public Function(ILogger<Function> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Logic for your function goes here.
    /// </summary>
    /// <param name="cloudEvent">The CloudEvent representing the Pub/Sub message.</param>
    /// <param name="data">The deserialized Pub/Sub message data.</param>
    /// <param name="cancellationToken">A cancellation token that is notified if the request is aborted.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task HandleAsync(CloudEvent cloudEvent, MessagePublishedData data, CancellationToken cancellationToken)
    {
        var storage = StorageClient.Create();
        var objectName = Guid.NewGuid().ToString() + ".json";

        _logger.LogInformation("Order function activated...");
        var body = data.Message.TextData;
        _logger.LogInformation("Order received: {Body}", body);

        // Create stream from the string - required by the Cloud Storage API        
        var byteArray = Encoding.UTF8.GetBytes(body);
        using var memoryStream = new MemoryStream(byteArray);
        
        _logger.LogInformation("Start uploading to Cloud Storage bucket {BucketName} as {ObjectName}...", bucketName, objectName);
        await storage.UploadObjectAsync(bucketName, objectName, null, memoryStream, cancellationToken: cancellationToken);
        _logger.LogInformation("Upload completed successfully.");
    }
}
