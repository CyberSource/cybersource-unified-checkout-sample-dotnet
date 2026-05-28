namespace Unified_Checkout_DotNet;

/// <summary>
/// CyberSource API credentials and target environment.
/// Update these values with your merchant credentials before deploying.
/// Migrate RunEnvironment to "api.cybersource.com" for production.
/// </summary>
public class CyberSourceConfiguration
{
    public string MerchantId     { get; } = "testrest";
    public string KeyId          { get; } = "08c94330-f618-42a3-b09d-e1e43be5efda";
    public string SecretKey      { get; } = "yBJxy6LjM2TmcPGu+GaJrHtkke25fPpUX+UY6/L/1tE=";
    public string RunEnvironment { get; } = "apitest.cybersource.com";
}
