// See https://aka.ms/new-console-template for more information

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

HostBuilder builder = new HostBuilder();
builder.ConfigureWebJobs(options =>
{
    options.AddAzureStorageBlobs();
    options.AddAzureStorageQueues();
});

builder.ConfigureLogging((context, logBuilder) =>
    logBuilder.AddConsole());

IHost host = builder.Build();
using(host)
    await host.RunAsync();