# Settings of the EvoPdf Next Self-hosted Service

The EvoPdf Next Self-hosted Service works without any configuration. This topic describes the settings you may want to change: the license key, the API keys, the address of the service, the pages it is allowed to load and the local files sent with a page.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/service-settings.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | How a Setting Is Given | 4 |
| `Sample2.json` | How a Setting Is Given | 5 |
| `Sample3.sh` | API Keys | 4 |
| `Sample4.sh` | HTTP API | 4 |

## How a Setting Is Given (Sample1.sh)

```bash
docker run -d -p 127.0.0.1:8440:8440 \
    -e EVOPDF_LICENSE_KEY=your-license-key \
    -e EVOPDF_CONVERSION__ALLOWLOCALHOSTACCESS=true \
    evopdf/evopdf-next-service:15.4.1
```

## How a Setting Is Given (Sample2.json)

```json
{
  "Network": { "Host": "0.0.0.0", "Port": 8440 },
  "Auth": { "ApiKeys": "your-api-key" },
  "Conversion": { "AllowLocalhostAccess": true }
}
```

## API Keys (Sample3.sh)

```bash
docker run --rm evopdf/evopdf-next-service:15.4.1 genkey

# from the folder of an installed service
./evopdf-next-service genkey
```

## HTTP API (Sample4.sh)

```bash
curl -X POST http://127.0.0.1:8440/convert/html \
  -H "Content-Type: application/json" \
  -d '{"html":"<h1>Hello World</h1>"}' \
  -o hello.pdf
```
