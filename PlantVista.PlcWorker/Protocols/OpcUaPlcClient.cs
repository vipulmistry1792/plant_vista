using Opc.Ua;
using Opc.Ua.Client;
using Opc.Ua.Configuration;

namespace PlantVista.PlcWorker.Protocols
{
    public class OpcUaPlcClient : IPlcClient
    {
        private Session? _session;
        private Subscription? _subscription;
        private readonly string _endpointUrl;

        public PlcDiagnostics Diagnostics { get; } = new();

        public OpcUaPlcClient(string endpointUrl)
        {
            _endpointUrl = endpointUrl;
        }

        // ✅ CORRECT SIGNATURE (ISession, not Session)
        private void Session_KeepAlive(ISession session, KeepAliveEventArgs e)
        {
            if (ServiceResult.IsBad(e.Status))
            {
                Diagnostics.IsConnected = false;
                Diagnostics.LastFailure = DateTime.UtcNow;
                Diagnostics.ConsecutiveFailures++;

                _ = Task.Run(ReconnectAsync);
            }
        }

        private async Task ReconnectAsync()
        {
            try
            {
                Dispose();
                await ConnectAsync();

                Diagnostics.IsConnected = true;
                Diagnostics.LastSuccess = DateTime.UtcNow;
                Diagnostics.ConsecutiveFailures = 0;
            }
            catch (Exception ex)
            {
                Diagnostics.LastError = ex.Message;
            }
        }

        public async Task<bool> ConnectAsync()
        {
            try
            {
                var config = new ApplicationConfiguration
                {
                    ApplicationName = "PlantVista.OPCUA",
                    ApplicationType = ApplicationType.Client,
                    SecurityConfiguration = new SecurityConfiguration
                    {
                        AutoAcceptUntrustedCertificates = true,
                        RejectSHA1SignedCertificates = false
                    },
                    TransportQuotas = new TransportQuotas
                    {
                        OperationTimeout = 60000
                    },
                    ClientConfiguration = new ClientConfiguration
                    {
                        DefaultSessionTimeout = 60000
                    }
                };

                await config.Validate(ApplicationType.Client);

                using var discovery = DiscoveryClient.Create(
                    new Uri(_endpointUrl),
                    EndpointConfiguration.Create(config));

                EndpointDescriptionCollection endpoints;
                discovery.GetEndpoints(null, _endpointUrl, null, null, out endpoints);

                var endpoint = new ConfiguredEndpoint(
                    null,
                    endpoints.OrderBy(e => e.SecurityLevel).First(),
                    EndpointConfiguration.Create(config));

                _session = await Session.Create(
                    config,
                    endpoint,
                    false,
                    "PlantVista",
                    60000,
                    null,
                    null);

                // ✅ ATTACH KEEPALIVE HERE (NOT IN CONSTRUCTOR)
                _session.KeepAlive += Session_KeepAlive;

                Diagnostics.IsConnected = _session.Connected;
                Diagnostics.LastSuccess = DateTime.UtcNow;
                Diagnostics.ConsecutiveFailures = 0;

                return _session.Connected;
            }
            catch (Exception ex)
            {
                Diagnostics.IsConnected = false;
                Diagnostics.LastFailure = DateTime.UtcNow;
                Diagnostics.LastError = ex.Message;
                Diagnostics.ConsecutiveFailures++;
                return false;
            }
        }

        public Task<string> ReadAsync(string address, string dataType)
        {
            var dv = _session!.ReadValue(NodeId.Parse(address));
            return Task.FromResult(dv?.Value?.ToString() ?? "0");
        }

        // 🔥 OPC UA SUBSCRIPTION (FIXED CAST)
        public void Subscribe(
            IEnumerable<(int TagId, string NodeId)> tags,
            Action<int, string, string> onData)
        {
            _subscription = new Subscription(_session!.DefaultSubscription)
            {
                PublishingInterval = 1000
            };

            foreach (var tag in tags)
            {
                var item = new MonitoredItem
                {
                    StartNodeId = NodeId.Parse(tag.NodeId),
                    AttributeId = Attributes.Value,
                    SamplingInterval = 1000,
                    DisplayName = tag.TagId.ToString()
                };

                item.Notification += (mon, args) =>
                {
                    if (args.NotificationValue is MonitoredItemNotification notification)
                    {
                        var dv = notification.Value;

                        var quality = dv.StatusCode == StatusCodes.Good
                            ? "GOOD"
                            : dv.StatusCode.ToString();

                        Diagnostics.LastSuccess = DateTime.UtcNow;

                        onData(
                            int.Parse(item.DisplayName),
                            dv.Value?.ToString() ?? "0",
                            quality);
                    }
                };

                _subscription.AddItem(item);
            }

            _session.AddSubscription(_subscription);
            _subscription.Create();
        }

        public void Dispose()
        {
            _subscription?.Delete(true);

            if (_session != null)
            {
                _session.KeepAlive -= Session_KeepAlive;
                _session.Close();
                _session.Dispose();
            }
        }
    }
}