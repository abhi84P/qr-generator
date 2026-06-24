# QR Generator

Blazor (.NET 10) QR code generator and decoder, built on clean architecture.

## Features
- **Generate** — pick a QR type (Bank Account, Employee Identity vCard, WhatsApp link), fill a schema-driven form, preview and download PNG.
- **Decode** — upload a QR image (PNG/JPG), get typed fields back, export to **PDF** or **Word**, or **email** the result.

## Projects
| Project | Role |
|---|---|
| `QrGenerator.Domain` | Enums, value objects. No dependencies. |
| `QrGenerator.Application` | Interfaces, payload builders, registry. |
| `QrGenerator.Infrastructure` | QRCoder, ZXing.Net, QuestPDF, OpenXML, MailKit. |
| `QrGenerator.Web` | Blazor Web App (Interactive Server). |
| `QrGenerator.Tests` | xUnit tests, incl. encode↔decode roundtrips. |

## Run
```
dotnet run --project src/QrGenerator.Web
```

## Test
```
dotnet test
```

## Email config
SMTP settings live under the `Smtp` section. Keep credentials out of source via user-secrets:
```
dotnet user-secrets set "Smtp:Host" "smtp.example.com" --project src/QrGenerator.Web
dotnet user-secrets set "Smtp:Username" "user" --project src/QrGenerator.Web
dotnet user-secrets set "Smtp:Password" "secret" --project src/QrGenerator.Web
dotnet user-secrets set "Smtp:FromAddress" "qr@example.com" --project src/QrGenerator.Web
```

## Add a new QR type
1. Add a value to `QrType`.
2. Add an `IQrPayloadBuilder` implementation (extend `QrPayloadBuilder`) defining its `Schema` and `Build`.
3. Register it in `AddQrApplication`.

The dropdown and form pick it up automatically — no UI changes.
