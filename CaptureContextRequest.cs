using System.Text.Json;

namespace Unified_Checkout_DotNet;

// ============================================================
// STEP 1 — BUILD THE CAPTURE CONTEXT REQUEST
// ============================================================
// The capture context is the starting point of every Unified Checkout
// session. This class defines the merchant-specific parameters that
// CyberSource uses to configure the payment widget:
//
//   - targetOrigins : the URL(s) of the page that will host the widget.
//                     CyberSource validates that the widget is only
//                     embedded on these origins (CORS enforcement).
//   - country / locale : drives regional payment method availability
//                        and UI language.
//   - data.orderInformation : order amount passed into the session so
//                             the widget can display it to the shopper.
//
// ToJson() serializes these parameters into the JSON body that is
// posted to POST /uc/v1/sessions (see SessionsService.cs).
// Update the values below to match your integration requirements.
// ============================================================

/// <summary>
/// Defines the parameters for the Unified Checkout v1 capture context request
/// sent to POST /uc/v1/sessions.
/// Update these values to match your integration requirements.
/// </summary>
public class CaptureContextRequest
{
    public string ToJson()
    {
        var body = new
        {
            // Must match the URL(s) of the page hosting the checkout widget.
            // CyberSource will reject widget initialization from any origin
            // not listed here.
            targetOrigins = new[] { "https://localhost:7053" },

            // Two-letter ISO country code and IETF locale tag.
            // These control which payment methods and UI language are offered.
            country = "US",
            locale  = "en_US",

            // Order details are nested under "data" per the v1 Sessions API schema.
            data = new
            {
                orderInformation = new
                {
                    amountDetails = new
                    {
                        totalAmount = "21.00",
                        currency    = "USD"
                    }
                }
            }
        };

        return JsonSerializer.Serialize(body);
    }
}
