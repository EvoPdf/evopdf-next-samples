# Using EvoPdf Next for .NET in Azure Container Apps

EvoPdf Next for .NET is a library that can be integrated into applications running in Azure Container Apps to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-azure-container-apps.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Build the Container Image | 1 |
| `Sample2.Dockerfile` | Dockerfile | 29 |
| `Sample3.sh` | Build the Container Image | 1 |
| `Sample4.sh` | Push the Image to Azure Container Registry | 3 |
| `Sample5.sh` | Push the Image to Azure Container Registry | 3 |
| `Sample6.sh` | Create the Container Apps Application | 12 |
| `Sample7.sh` | Troubleshooting | 2 |

## Build the Container Image (Sample1.sh)

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```

## Dockerfile (Sample2.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install the packages required by the HTML to PDF Converter
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published application
COPY publish/ .

# Ensure execute permissions for the HTML to PDF Converter runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_loadhtml

# Ensure execute permissions for the PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor

# Listen on port 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Start the application
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

## Build the Container Image (Sample3.sh)

```bash
docker build --platform linux/amd64 -t pdf-app .
```

## Push the Image to Azure Container Registry (Sample4.sh)

```bash
az group create --name pdf-app-rg --location eastus
az acr create --resource-group pdf-app-rg --name myregistry --sku Basic --admin-enabled true
az acr credential show --name myregistry --query "passwords[0].value" -o tsv
```

## Push the Image to Azure Container Registry (Sample5.sh)

```bash
docker login myregistry.azurecr.io -u myregistry
docker tag pdf-app myregistry.azurecr.io/pdf-app:1
docker push myregistry.azurecr.io/pdf-app:1
```

## Create the Container Apps Application (Sample6.sh)

```bash
az extension add --name containerapp --upgrade --yes
az provider register --namespace Microsoft.App --wait
az provider register --namespace Microsoft.OperationalInsights --wait

az containerapp env create --name pdf-env --resource-group pdf-app-rg --location eastus

az containerapp create --name pdf-app --resource-group pdf-app-rg --environment pdf-env \
  --image myregistry.azurecr.io/pdf-app:1 --registry-server myregistry.azurecr.io \
  --registry-username myregistry \
  --registry-password "$(az acr credential show --name myregistry --query 'passwords[0].value' -o tsv)" \
  --ingress external --target-port 8080 --cpu 2 --memory 4Gi --min-replicas 1 --max-replicas 3 \
  --query properties.configuration.ingress.fqdn -o tsv
```

## Troubleshooting (Sample7.sh)

```bash
az containerapp logs show --name pdf-app --resource-group pdf-app-rg --type console --tail 100
az containerapp logs show --name pdf-app --resource-group pdf-app-rg --type system --tail 50
```
