docker run -d --name evopdf \
    -p 127.0.0.1:8440:8440 \
    -e EVOPDF_LICENSE_KEY=your-license-key \
    evopdf/evopdf-next-service:15.1.0
