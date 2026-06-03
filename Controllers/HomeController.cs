using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Unified_Checkout_DotNet.Models;

namespace Unified_Checkout_DotNet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public async Task<IActionResult> Checkout()
        {
            // ============================================================
            // STEP 1 — CREATE THE CAPTURE CONTEXT
            // ============================================================
            // The capture context is a server-side JWT issued by CyberSource
            // that encodes the merchant's session configuration (origins,
            // order amount, locale, etc.). It authorizes the browser-side
            // SDK to render the payment widget for this specific session.
            //
            // Flow:
            //   1. CaptureContextRequest.ToJson() builds the JSON request body.
            //   2. SessionsService posts it to POST /uc/v1/sessions with
            //      HTTP Signature authentication.
            //   3. CyberSource returns a signed JWT (the capture context).
            // ============================================================
            try
            {
                string requestJson = new CaptureContextRequest().ToJson();
                string sessionJwt  = await new SessionsService().GenerateCaptureContextAsync(requestJson);

                // ============================================================
                // STEP 2 — VALIDATE THE CAPTURE CONTEXT JWT AND EXTRACT CLAIMS
                // ============================================================
                // The session JWT returned by CyberSource is signed with RS256
                // (RSA + SHA-256). Before trusting any value in it we validate
                // the signature against CyberSource's published public key.
                //
                // Why this matters:
                //   An attacker who can intercept or replace the HTTPS response
                //   from the CyberSource API (MITM, DNS poisoning, compromised
                //   intermediary) could craft a JWT that sets clientLibrary to
                //   a malicious script URL. Without signature validation, those
                //   forged values would flow directly into the checkout page and
                //   be loaded by every customer's browser in the payment context.
                //   Validating the RS256 signature makes this attack impossible:
                //   the attacker cannot forge a valid signature without
                //   CyberSource's private key.
                //
                // How validation works (see CaptureContextValidator.cs):
                //   1. The JWT header's "kid" field identifies the signing key.
                //   2. CaptureContextValidator fetches the matching RSA public
                //      key from GET /flex/v2/public-keys/{kid} and caches it.
                //   3. JwtSecurityTokenHandler.ValidateToken() verifies the
                //      signature and the token's expiry window.
                //   4. Claims are extracted only from the validated token.
                //
                // After validation, two values are extracted from "ctx[0].data":
                //
                //   clientLibrary          — versioned URL of SecureAcceptance.js.
                //   clientLibraryIntegrity — SRI hash of that exact JS file.
                //
                // These values must come from the JWT and must never be
                // hardcoded. CyberSource rotates the library version and hash
                // periodically; reading them from the JWT guarantees the correct
                // version is always used for the active session.
                //
                // The SRI hash is set on the <script> tag in the view so the
                // browser independently verifies the downloaded file before
                // executing it. This server-side JWT validation and the
                // browser-side SRI check form two independent layers of tamper
                // protection for the payment widget script.
                // ============================================================
                var config    = new CyberSourceConfiguration();
                var jsonToken = await CaptureContextValidator.ValidateAndReadAsync(
                    sessionJwt, config.RunEnvironment);

                var ctxClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "ctx");
                if (ctxClaim != null)
                {
                    // The "ctx" claim is a JSON array; wrap it to parse correctly.
                    var ctxData = JsonDocument.Parse($"[{ctxClaim.Value}]").RootElement;
                    var data    = ctxData[0].GetProperty("data");

                    // Extract the versioned JS library URL and its SRI hash.
                    // These are passed to the view for dynamic script loading.
                    ViewBag.ScriptUrl       = data.GetProperty("clientLibrary").GetString();
                    ViewBag.ScriptIntegrity = data.GetProperty("clientLibraryIntegrity").GetString();

                    Debug.WriteLine($"[HomeController] Extracted clientLibrary: {ViewBag.ScriptUrl}");
                    Debug.WriteLine($"[HomeController] Extracted clientLibraryIntegrity: {ViewBag.ScriptIntegrity}");
                }

                // Pass the full session JWT to the view. The client-side SDK
                // (VAS.UnifiedCheckout) requires it to initialize the payment widget.
                ViewBag.SessionJwt = sessionJwt;
            }
            catch (Exception e)
            {
                _logger.LogError("Exception calling Sessions API: {Message}", e.Message);
            }

            Debug.WriteLine("[HomeController] Rendering checkout view");
            return View();
        }

        [HttpPost]
        public IActionResult CompletePaymentResponse()
        {
            // Receive the payment result JWT posted back from the browser
            // after the shopper completes the payment flow in the widget.
            var response = Request.Form["response"];
            ViewBag.Response = response.ToString();

            // Decode the JWT payload (middle segment) for display.
            // JWTs are base64url-encoded; pad and convert to standard base64
            // before decoding.
            string? jwtPayloadJson = null;
            if (!string.IsNullOrEmpty(response))
            {
                var parts = response.ToString().Split('.');
                if (parts.Length == 3)
                {
                    var payload = parts[1];
                    int mod4 = payload.Length % 4;
                    if (mod4 > 0)
                        payload += new string('=', 4 - mod4);
                    var bytes = Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/'));
                    jwtPayloadJson = System.Text.Encoding.UTF8.GetString(bytes);
                }
            }

            ViewBag.JwtPayloadJson = jwtPayloadJson;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
