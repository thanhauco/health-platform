using System.Net;
using System.Net.Sockets;
using System.Text;
using BuildingBlocks.HL7;

public class HL7Listener : BackgroundService
{
    private readonly TcpListener _listener;
    private readonly HL7Parser _parser;
    private readonly ILogger<HL7Listener> _logger;

    public HL7Listener(ILogger<HL7Listener> logger)
    {
        _listener = new TcpListener(IPAddress.Any, 2575);
        _parser = new HL7Parser();
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _listener.Start();
        while (!stoppingToken.IsCancellationRequested)
        {
            var client = await _listener.AcceptTcpClientAsync();
            _ = HandleClient(client);
        }
    }

    private async Task HandleClient(TcpClient client)
    {
        // Read and parse HL7 message
    }
}