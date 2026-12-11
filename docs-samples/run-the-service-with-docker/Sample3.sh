docker run --rm evopdf/evopdf-next-service:15.1.0 genkey

docker run -d --name evopdf \
    -p 8440:8440 \
    -e EVOPDF_LICENSE_KEY=your-license-key \
    -e EVOPDF_API_KEYS=your-api-key \
    evopdf/evopdf-next-service:15.1.0
