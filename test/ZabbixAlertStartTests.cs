using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Sufficit.Gateway.Zabbix;
using Sufficit.Gateway.Zabbix.EntityFramework;
using Sufficit.Telephony;
using Sufficit.Telephony.CallDispatch;

namespace Sufficit.Gateway.Zabbix.Tests;

public sealed class ZabbixAlertStartTests
{
    [Fact]
    public async Task DisabledIntegration_RecordsTheAlertWithoutDispatching()
    {
        var database = Guid.NewGuid().ToString();
        var services = new ServiceCollection()
            .AddDbContext<EFZabbixGatewayDBContext>(options => options.UseInMemoryDatabase(database))
            .BuildServiceProvider();
        var integration = new ZabbixGatewayIntegration
        {
            Id = Guid.NewGuid(),
            ContextId = Guid.NewGuid(),
            Title = "Disabled",
            Enabled = false,
            CallDispatchId = Guid.NewGuid(),
        };
        using (var scope = services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EFZabbixGatewayDBContext>();
            db.Integrations.Add(integration);
            db.Destinations.Add(new ZabbixGatewayDestination
            {
                Id = Guid.NewGuid(), IntegrationId = integration.Id, ContextId = integration.ContextId,
                Title = "On call", PhoneNumber = "5521900000000", Priority = 1, Enabled = true,
            });
            await db.SaveChangesAsync();
        }
        var service = new ZabbixGatewayService(
            new ZabbixGatewayEFProvider(services.GetRequiredService<IServiceScopeFactory>()),
            new NoTelephony(), NullLogger<ZabbixGatewayService>.Instance);

        var result = await service.StartAlertAsync(integration.ContextId, integration.Id,
            new ZabbixAlertStartRequest { SourceEventId = "42", Host = "zabbix server", Severity = "High" });

        Assert.True(result.Accepted);
        Assert.Equal(ZabbixGatewayMessageCodes.AlertAcceptedIntegrationDisabled, result.MessageCode);
        Assert.Equal(0, result.ValidatedDestinationCount);
        using var check = services.CreateScope();
        var execution = Assert.Single(check.ServiceProvider.GetRequiredService<EFZabbixGatewayDBContext>().Executions);
        Assert.Equal(result.AlertId, execution.Id);
        Assert.Equal("42", execution.SourceEventId);
        Assert.Equal(ZabbixAlertExecutionStatus.Validated, execution.Status);
        Assert.Equal(ZabbixGatewayMessageCodes.IntegrationDisabled, execution.ErrorCode);
        Assert.NotNull(execution.FinishedAtUtc);
    }

    private sealed class NoTelephony : IZabbixTelephonyBridge
    {
        public bool IsTollFreeIdentifier(string identifier) => throw Unexpected();
        public Task<DirectInwardDialing?> GetIdentifierAsync(string identifier, CancellationToken cancellationToken = default) => throw Unexpected();
        public Task<CallDispatchConfiguration?> GetCallDispatchConfigurationAsync(Guid id, CancellationToken cancellationToken = default) => throw Unexpected();
        public Task<CallDispatchStartResult> StartCallDispatchAsync(CallDispatchRequest request, CancellationToken cancellationToken = default) => throw Unexpected();
        public Task<CallDispatchExecution?> GetCallDispatchExecutionAsync(Guid dispatchId, CancellationToken cancellationToken = default) => throw Unexpected();
        private static InvalidOperationException Unexpected() => new("A disabled integration must not reach telephony.");
    }
}
