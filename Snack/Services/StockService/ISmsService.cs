public interface ISmsService
{
	Task<bool> EnvoyerSmsAsync(string message, string numero);
	
}
