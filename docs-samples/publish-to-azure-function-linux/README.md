# Using EvoPdf Next for .NET in Azure Functions on Linux

EvoPdf Next for .NET is a library that can be integrated into Azure Functions for Linux to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-azure-function-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Install Only the Required Dependency Packages | 1 |
| `Sample2.cs` | Install Only the Required Dependency Packages | 1 |
| `Sample3.cs` | Set HTML Loader Path | 1 |
| `Sample4.cs` | Set PDF Processor Path | 1 |
| `Sample5.sh` | Install Required Linux Packages via SSH | 1 |
| `Sample6.sh` | Copy Runtime and Grant Execution Permission | 1 |
| `Sample7.sh` | Copy Runtime and Grant Execution Permission | 1 |
| `Sample8.sh` | Copy Runtime and Grant Execution Permission | 1 |
| `Sample9.sh` | Alternative: Deploy a Zip Archive Extracted in the Application Folder | 6 |
| `Sample10.cs` | Alternative: Deploy a Zip Archive Extracted in the Application Folder | 1 |
| `Sample11.sh` | Alternative: Deploy a Zip Archive Extracted in the Application Folder | 2 |
| `Sample12.sh` | Alternative: Deploy the Function App as a Container Image | 1 |
| `Sample13.Dockerfile` | Dockerfile | 20 |
| `Sample14.sh` | Alternative: Deploy the Function App as a Container Image | 7 |

## Install Only the Required Dependency Packages (Sample1.cs)

```csharp
Installation.ConfigureRuntime(true, null, "apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0");
```

## Install Only the Required Dependency Packages (Sample2.cs)

```csharp
PdfProcessorInstallation.ConfigureRuntime(true, null);
```

## Set HTML Loader Path (Sample3.cs)

```csharp
converter.HtmlLoaderFilePath = "/tmp/evopdf_runtimes/linux-x64/native/evopdf_loadhtml";
```

## Set PDF Processor Path (Sample4.cs)

```csharp
pdfProcessorComponent.PdfLoaderFilePath = "/tmp/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor";
```

## Install Required Linux Packages via SSH (Sample5.sh)

```bash
apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0
```

## Copy Runtime and Grant Execution Permission (Sample6.sh)

```bash
cp -r /home/site/wwwroot/evopdf_runtimes /tmp/evopdf_runtimes
```

## Copy Runtime and Grant Execution Permission (Sample7.sh)

```bash
chmod +x /tmp/evopdf_runtimes/linux-x64/native/evopdf_loadhtml
```

## Copy Runtime and Grant Execution Permission (Sample8.sh)

```bash
chmod +x /tmp/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor
```

## Alternative: Deploy a Zip Archive Extracted in the Application Folder (Sample9.sh)

```bash
az group create --name pdf-app-rg --location eastus
az appservice plan create --name pdf-plan --resource-group pdf-app-rg --is-linux --sku B2
az storage account create --name mystorage --resource-group pdf-app-rg --sku Standard_LRS
az functionapp create --name pdf-func --resource-group pdf-app-rg --plan pdf-plan \
  --storage-account mystorage --functions-version 4 \
  --runtime dotnet-isolated --runtime-version 10 --os-type Linux
```

## Alternative: Deploy a Zip Archive Extracted in the Application Folder (Sample10.cs)

```csharp
Installation.ConfigureRuntime(false, null, "apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0");
```

## Alternative: Deploy a Zip Archive Extracted in the Application Folder (Sample11.sh)

```bash
dotnet publish -c Release -o publish
az functionapp deployment source config-zip --name pdf-func --resource-group pdf-app-rg --src publish.zip
```

## Alternative: Deploy the Function App as a Container Image (Sample12.sh)

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```

## Dockerfile (Sample13.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated10.0

# Install the packages required by the HTML to PDF Converter
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true

# Copy the published function app
COPY publish/ /home/site/wwwroot

# Ensure execute permissions for the HTML to PDF Converter and PDF Processor runtimes
RUN chmod +x /home/site/wwwroot/evopdf_runtimes/linux-x64/native/evopdf_loadhtml \
    /home/site/wwwroot/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor
```

## Alternative: Deploy the Function App as a Container Image (Sample14.sh)

```bash
docker build --platform linux/amd64 -t pdf-func .

az functionapp create --name pdf-func --resource-group pdf-app-rg --plan pdf-plan \
  --storage-account mystorage --functions-version 4 \
  --image myregistry.azurecr.io/pdf-func:1 --registry-server myregistry.azurecr.io \
  --registry-username myregistry \
  --registry-password "$(az acr credential show --name myregistry --query 'passwords[0].value' -o tsv)"
```
