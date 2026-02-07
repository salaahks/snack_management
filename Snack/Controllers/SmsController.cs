using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[ApiController]
[Route("api/sms")]
public class SmsController : ControllerBase
{
    private readonly ISmsService _smsService;

    public SmsController(ISmsService smsService)
    {
        _smsService = smsService;
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendSms([FromBody] SmsRequest request)
    {
        var result = await _smsService.EnvoyerSmsAsync(request.Message, request.PhoneNumber);
        return result ? Ok("✅ SMS envoyé.") : BadRequest("❌ Échec de l'envoi.");
    }
    [HttpGet("test-sms")]
    public async Task<IActionResult> TestSms([FromServices] ISmsService smsService)
    {
        bool result = await smsService.EnvoyerSmsAsync("+212616784273", "Test de SMS depuis l'API ");
        return result ? Ok("SMS envoyé ✅") : StatusCode(500, "Échec de l'envoi ❌");
    }

}

public class SmsRequest
{
    public string PhoneNumber { get; set; }
    public string Message { get; set; }
}

