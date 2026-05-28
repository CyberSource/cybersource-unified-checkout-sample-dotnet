# Unified Checkout Sample Application (.NET)

## Introduction

Unified Checkout is a CyberSource-hosted JavaScript library that embeds an all-in-one payment widget on your checkout page. It also handles all of the sensitive payment information and calls CyberSource's Flex API on your behalf to make accepting a variety of payment methods safer and easier.

This product has support for manual card entry, Click to Pay, Apple Pay, Google Pay, Paypal and other payment options. 

This sample is built with **ASP.NET Core 8 MVC**. It is intentionally minimal — a single controller, two views, and no persistence layer — so you can focus on the integration itself rather than application scaffolding.

**Documentation**
- [Unified Checkout Developer Guide](https://developer.cybersource.com/docs/cybs/en-us/unified-checkout/developer/all/rest/unified-checkout/uc-about-guide.html)
- [Click to Pay Drop-in UI Guide](https://developer.cybersource.com/docs/cybs/en-us/click-to-pay/developer/all/rest/click-to-pay.html)

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

---

## Setup Instructions

### 1. Configure Merchant Credentials

Open `CyberSourceConfiguration.cs` and replace the placeholder values with your own merchant credentials:

```csharp
public string MerchantId     { get; } = "your_merchant_id";
public string KeyId          { get; } = "your_key_id";
public string SecretKey      { get; } = "your_secret_key";
public string RunEnvironment { get; } = "apitest.cybersource.com";
```

| Property | Description |
|---|---|
| `MerchantId` | Your CyberSource merchant ID |
| `KeyId` | Shared Secret Key ID (serial number) from the EBC Portal |
| `SecretKey` | Shared Secret Key value from the EBC Portal |
| `RunEnvironment` | `"apitest.cybersource.com"` for test, `"api.cybersource.com"` for production |

Obtain test credentials from the [EBC Test Portal](https://ebc2test.cybersource.com/). If you do not have an account, see [Getting Started with CyberSource](https://developer.cybersource.com/hello-world.html).

### 2. (Optional) Adjust the Capture Context Request

Open `CaptureContextRequest.cs` to customise the session parameters sent to CyberSource:

| Field | Default | Description |
|---|---|---|
| `targetOrigins` | `https://localhost:7053` | URL(s) of the page hosting the widget. CyberSource rejects widget initialisation from any origin not listed here. Must match the URL you browse to. |
| `country` | `US` | Two-letter ISO country code — controls payment method availability |
| `locale` | `en_US` | IETF locale tag — controls widget UI language |
| `totalAmount` | `21.00` | Order amount |
| `currency` | `USD` | Three-letter ISO currency code |

See the [Capture Context documentation](https://developer.cybersource.com/docs/cybs/en-us/unified-checkout/developer/all/rest/unified-checkout/uc-getting-started-integration-flow/uc-setup-capture-context.html) for the full list of supported parameters.

### 3. Restore Dependencies and Run

```shell
dotnet restore
dotnet run
```

To use a specific launch profile:

```shell
dotnet run --launch-profile https   # HTTPS — https://localhost:7053
dotnet run --launch-profile http    # HTTP  — http://localhost:5065
```

---

## Using the Application

> **Important:** This application connects to CyberSource's test environment. Do not use real card numbers or personal information.

- Navigate to [https://localhost:7053](https://localhost:7053) (or [http://localhost:5065](http://localhost:5065) for the HTTP profile)
- Your browser may display a certificate warning for the ASP.NET Core development certificate — it is safe to proceed during local development
- The `targetOrigins` value in `CaptureContextRequest.cs` must match the URL you are using, otherwise the widget will fail to initialise

### Test Cards

For a full list of test card numbers see the [CyberSource Test Card Numbers reference](https://developer.cybersource.com/docs/cybs/en-us/payments/developer/ctv/rest/payments/payments-intro/payments-testing-services/payments-testing-cards.html).

For additional 3DS test scenarios see the [Payer Authentication test cases guide](https://developer.cybersource.com/library/documentation/dev_guides/Payer_Authentication_SCMP_API/html/Topics/Test_Cases_for_3D_Secure_2_x.htm).

For Google Pay testing, use [Google's test card suite](https://developers.google.com/pay/api/android/guides/resources/test-card-suite).

---

## Application Architecture

| File | Purpose |
|---|---|
| `CyberSourceConfiguration.cs` | Merchant credentials and target environment — update this to switch accounts or go to production |
| `CaptureContextRequest.cs` | Capture context request body (targetOrigins, country, locale, order amount) — update this to change checkout behaviour |
| `SessionsService.cs` | HTTP Signature authentication and `POST /uc/v1/sessions` call |
| `CaptureContextValidator.cs` | Fetches CyberSource's public key and validates the RS256 JWT signature before claims are trusted |
| `Controllers/HomeController.cs` | Thin orchestration — calls Sessions API, validates JWT, sets ViewBag |
| `Views/Home/Checkout.cshtml` | Checkout UI with v1 JS SDK integration |
| `Views/Home/CompletePaymentResponse.cshtml` | Displays decoded payment result JWT |
| `Program.cs` | Minimal hosting setup and custom route registration |

---

## Payment Flow

The following describes the end-to-end flow for a single checkout:

1. The browser requests `GET /`. The server calls `POST /uc/v1/sessions` to obtain a signed capture context JWT from CyberSource.
2. The server validates the JWT's RS256 signature against CyberSource's published public key (`GET /flex/v2/public-keys/{kid}`). Claims are only extracted after the signature check passes.
3. The validated `clientLibrary` URL and `clientLibraryIntegrity` SRI hash are passed to the view.
4. The browser dynamically loads `SecureAcceptance.js` from `clientLibrary` and verifies its integrity via the browser's Subresource Integrity mechanism before executing it.
5. `VAS.UnifiedCheckout(sessionJWT)` initialises the payment client. `createCheckout()` → `mount('#payment-buttons')` renders the payment widget.
6. The shopper selects a payment method and completes the interaction. `complete()` returns a payment result JWT.
7. The browser POSTs the result JWT to `POST /completePaymentResponse`. The server decodes and displays the payload.

---

## Important Notes

- **HTTP Signature authentication is deprecated** by CyberSource as of September 2026. Migrate to JWT authentication before that date. See the [CyberSource authentication documentation](https://developer.cybersource.com/docs/cybs/en-us/platform/developer/all/rest/rest-getting-started/restgs-http-message-intro/restgs-http-message-conf-intro.html) for migration guidance.
- This sample is intentionally minimal and is not suitable for production use as-is. It has no secrets management, no database, and no production-grade error handling. Credentials should never be hardcoded in source files in a real deployment.
