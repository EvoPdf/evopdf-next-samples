# Run the EvoPdf Next Self-hosted Service with Docker

This topic shows how to start the EvoPdf Next Self-hosted Service as a Docker container, on your development machine or on a server.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/run-the-service-with-docker.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Start the Container | 4 |
| `Sample2.sh` | Start the Container | 1 |
| `Sample3.sh` | Serve Other Machines | 7 |
| `Sample4.yml` | Use Docker Compose | 10 |

## Start the Container (Sample1.sh)

```bash
docker run -d --name evopdf \
    -p 127.0.0.1:8440:8440 \
    -e EVOPDF_LICENSE_KEY=your-license-key \
    evopdf/evopdf-next-service:15.4.1
```

## Start the Container (Sample2.sh)

```bash
curl http://127.0.0.1:8440/version
```

## Serve Other Machines (Sample3.sh)

```bash
docker run --rm evopdf/evopdf-next-service:15.4.1 genkey

docker run -d --name evopdf \
    -p 8440:8440 \
    -e EVOPDF_LICENSE_KEY=your-license-key \
    -e EVOPDF_API_KEYS=your-api-key \
    evopdf/evopdf-next-service:15.4.1
```

## Use Docker Compose (Sample4.yml)

```yaml
services:
  evopdf:
    image: evopdf/evopdf-next-service:15.4.1
    environment:
      EVOPDF_LICENSE_KEY: your-license-key

  app:
    build: .
    depends_on:
      - evopdf
```
