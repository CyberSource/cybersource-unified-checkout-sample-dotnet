using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Unified_Checkout_DotNet;

// ============================================================
// STEP 1 (continued) — CALL THE SESSIONS API
// ============================================================
// This service sends the capture context request (built in
// CaptureContextRequest.cs) to the CyberSource Sessions API:
//
//   POST https://{runEnvironment}/uc/v1/sessions
//
// Authentication uses HTTP Signature (HMAC-SHA256). The signature
// proves to CyberSource that the request originated from a merchant
// holding the correct secret key without transmitting the key itself.
//
// HTTP Signature construction (per CyberSource spec):
//   1. Compute a SHA-256 digest of the request body.
//   2. Build a canonical "signing string" from specific headers
//      in a defined order.
//   3. Sign that string with HMAC-SHA256 using the base64-decoded
//      merchant secret key.
//   4. Attach the resulting signature in the "Signature" request header.
//
// IMPORTANT: HTTP Signature authentication is deprecated by CyberSource
// as of September 2026. Migrate to JWT authentication before that date.
// Reference: https://developer.cybersource.com/docs/cybs/en-us/platform/
//            developer/all/rest/rest-getting-started/restgs-http-message-intro/
//            restgs-http-message-conf-intro.html
// ============================================================

/// <summary>
/// Posts the capture context request to the CyberSource Sessions API
/// using HTTP Signature authentication.
/// </summary>
public class SessionsService
{
    private static readonly HttpClient _httpClient = new();
    private const string SessionsPath = "/uc/v1/sessions";

    public async Task<string> GenerateCaptureContextAsync(string requestBody)
    {
        var config = new CyberSourceConfiguration();

        // RFC 7231 date format required by the HTTP Signature spec.
        string date = DateTime.UtcNow.ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'");

        // Step 1: Compute a SHA-256 digest of the raw request body.
        // This digest is included both as a request header and in the
        // signing string, ensuring the body cannot be tampered with
        // in transit without invalidating the signature.
        string digest = ComputeDigest(requestBody);

        // Step 2: Build the signing string.
        // Each line is "{header-name}: {value}". The order here must
        // exactly match the 'headers' field in the Signature header below.
        // Note: 'request-target' without parentheses is required since
        // the April 2024 CyberSource security update.
        string signingString =
            $"host: {config.RunEnvironment}\n" +
            $"date: {date}\n" +
            $"request-target: post {SessionsPath}\n" +
            $"digest: {digest}\n" +
            $"v-c-merchant-id: {config.MerchantId}";

        // Step 3: Sign the signing string with HMAC-SHA256.
        string signature = ComputeHmacSignature(signingString, config.SecretKey);

        // Step 4: Assemble the Signature header value.
        // 'headers' must list the signed headers in the same order
        // as the signing string constructed above.
        string signatureHeader =
            $"keyid=\"{config.KeyId}\", " +
            $"algorithm=\"HmacSHA256\", " +
            $"headers=\"host date request-target digest v-c-merchant-id\", " +
            $"signature=\"{signature}\"";

        // Build the HTTP request with all required authentication headers.
        var request = new HttpRequestMessage(HttpMethod.Post,
            $"https://{config.RunEnvironment}{SessionsPath}");

        request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
        request.Headers.TryAddWithoutValidation("host", config.RunEnvironment);
        request.Headers.Add("date", date);
        request.Headers.Add("digest", digest);
        request.Headers.Add("v-c-merchant-id", config.MerchantId);
        request.Headers.Add("Signature", signatureHeader);

        // Send the request. On success, the response body is the session JWT
        // (the capture context) which is returned to the caller.
        // On failure, the full CyberSource error response is included in the
        // exception message to aid debugging.
        Debug.WriteLine($"[SessionsService] POST https://{config.RunEnvironment}{SessionsPath} — merchant: {config.MerchantId}");
        var response = await _httpClient.SendAsync(request);
        string responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Sessions API returned {(int)response.StatusCode} {response.StatusCode}: {responseBody}");

        Debug.WriteLine($"[SessionsService] Capture context received — HTTP {(int)response.StatusCode}");
        return responseBody;
    }

    // Computes SHA-256 hash of the request body and formats it as
    // "SHA-256={base64}" per the HTTP Digest header spec (RFC 3230).
    private static string ComputeDigest(string body)
    {
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(body));
        return "SHA-256=" + Convert.ToBase64String(hash);
    }

    // Signs the canonical signing string using HMAC-SHA256 with the
    // base64-decoded merchant secret key.
    private static string ComputeHmacSignature(string signingString, string secretKey)
    {
        var keyBytes = Convert.FromBase64String(secretKey);
        using var hmac = new HMACSHA256(keyBytes);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signingString));
        return Convert.ToBase64String(hash);
    }
}
