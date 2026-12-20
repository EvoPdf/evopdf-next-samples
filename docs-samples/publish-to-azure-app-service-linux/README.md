# Using EvoPdf Next for .NET on  Azure App Service for Linux

EvoPdf Next for .NET is a library that can be integrated into applications running on Azure App Service for Linux to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-azure-app-service-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Install Only the Required Dependency Packages | 1 |
| `Sample2.sh` | Install Only the Required Dependency Packages | 1 |
| `Sample3.cs` | Install Only the Required Dependency Packages | 1 |
| `Sample4.sh` | Install Required Packages via SSH | 1 |
| `Sample5.sh` | Alternative: Deploy a Container Image to App Service | 8 |

## Install Only the Required Dependency Packages (Sample1.sh)

```bash
apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0 &&
```

## Install Only the Required Dependency Packages (Sample2.sh)

```bash
apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0 && dotnet <your_application_name>.dll
```

## Install Only the Required Dependency Packages (Sample3.cs)

```csharp
Installation.ConfigureRuntime(false, null, "apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0");
```

## Install Required Packages via SSH (Sample4.sh)

```bash
apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0
```

## Alternative: Deploy a Container Image to App Service (Sample5.sh)

```bash
az appservice plan create --name pdf-plan --resource-group pdf-app-rg --is-linux --sku B2

az webapp create --name pdf-app --resource-group pdf-app-rg --plan pdf-plan \
  --container-image-name myregistry.azurecr.io/pdf-app:1 \
  --container-registry-user myregistry \
  --container-registry-password "$(az acr credential show --name myregistry --query 'passwords[0].value' -o tsv)"

az webapp config appsettings set --name pdf-app --resource-group pdf-app-rg --settings WEBSITES_PORT=8080
```
