using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Vonage;
using Vonage.Request;
using Vonage.Messaging;
using System;
using System.Threading.Tasks;

public class VonageSmsService : ISmsService
{
    private readonly ILogger<VonageSmsService> _logger;
    private readonly string _apiKey;
    private readonly string _apiSecret;
    private readonly string _senderName;

    public VonageSmsService(ILogger<VonageSmsService> logger, IConfiguration configuration)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _apiKey = configuration["Vonage:ApiKey"] ?? throw new ArgumentNullException("Vonage:ApiKey");
        _apiSecret = configuration["Vonage:ApiSecret"] ?? throw new ArgumentNullException("Vonage:ApiSecret");
        _senderName = configuration["Vonage:Sender"] ?? "SnackApp"; // nom personnalisé avec fallback
    }

    public async Task<bool> EnvoyerSmsAsync(string message, string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("Le numéro de téléphone ne peut pas être vide.", nameof(numero));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Le message ne peut pas être vide.", nameof(message));

        try
        {
            var credentials = Credentials.FromApiKeyAndSecret(_apiKey, _apiSecret);
            var client = new VonageClient(credentials);

            var request = new SendSmsRequest
            {
                To = numero,
                From = _senderName,
                Text = message
            };

            var response = await client.SmsClient.SendAnSmsAsync(request);

            if (response.Messages[0].Status == "0")
            {
                 return true;
            }
            else
            {
                 return false;
            }
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}
