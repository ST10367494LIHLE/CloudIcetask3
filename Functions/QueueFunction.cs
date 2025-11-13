using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure.Data.Tables;

namespace QueueToTableFunction.Functions
{
    public class QueueFunction
    {
        private readonly ILogger _logger;

        public QueueFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<QueueFunction>();
        }

        [Function("QueueFunction")]
        public async Task Run(
            [QueueTrigger("%QueueName%", Connection = "AzureWebJobsStorage")] string message)
        {
            _logger.LogInformation($"Queue message received: {message}");

            // Create table client
            var tableClient = new TableClient(
                Environment.GetEnvironmentVariable("AzureWebJobsStorage"),
                Environment.GetEnvironmentVariable("TableName")
            );

            await tableClient.CreateIfNotExistsAsync();

            var entity = new TableEntity("Orders", Guid.NewGuid().ToString())
            {
                { "Message", message }
            };

            await tableClient.AddEntityAsync(entity);
        }
    }
}