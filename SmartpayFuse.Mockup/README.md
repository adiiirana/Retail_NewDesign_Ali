# Smartpay Fuse POS Mockup

Standalone WinForms app to test **Smartpay Fuse sandbox** payments before wiring into `OfflineRetailV2`.

It does **not** change your main POS project.

## Requirements

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run

```powershell
cd E:\XEPOS\Retail2025\SmartpayFuse.Mockup\SmartpayFuse.Mockup
dotnet run
```

Or open `SmartpayFuse.Mockup.sln` in Visual Studio and press F5.

## Modes

| Mode | What it does |
|---|---|
| **Mock** (default) | Approves/declines locally — no network. Use to validate till UI flow. |
| **Sandbox API** | Uncheck Mock, enter **Fuse** REST keys, charge against `api.smartpayfuse-test.barclaycard` only |

The app calls **Smartpay Fuse REST directly** (`https://api.smartpayfuse-test.barclaycard/pts/v2/payments`) with HTTP Signature. No CyberSource.com host.

Note: some docs list `apitest.smartpayfuse.barclaycard`, but that hostname does not resolve; use `api.smartpayfuse-test.barclaycard` (same pattern as the test portal).

### Mock decline

Set amount to **10.51** (or use **Decline demo £10.51**).

## Sandbox credentials

1. Log in: https://admin.smartpayfuse-test.barclaycard/ebc2  
2. **Payment Configuration → Key Management → Generate Key → REST Shared Secret**  
3. Paste into the mockup:
   - **Merchant ID** — org / transacting MID from the portal (e.g. `7867123_1789751960`)
   - **Key ID**
   - **Shared secret**
4. Uncheck **Mock mode**, click **Save settings**, then **CHARGE**
5. Confirm the txn under **Transaction Management** in the portal

Settings are stored next to the EXE as `fuse-settings.json`.

## Test cards

| Brand | Number | Exp | CVV |
|---|---|---|---|
| Visa | 4111111111111111 | 12/2030 | 123 |
| Mastercard | 5555555555554444 | 12/2030 | 123 |

Sandbox only — never use real cards.

## What this proves vs does not

- Proves: keyed / MOTO-style REST payment from a till-like UI  
- Does **not**: Chip & PIN / contactless PED (that needs Payworks + Miura)

## Later integration into OfflineRetailV2

Reuse `FusePaymentService` + `FuseSettings` patterns: call `ChargeAsync` from your card tender button with the sale total and (if keyed) card fields, then store `Payment ID` / auth code on the receipt.
