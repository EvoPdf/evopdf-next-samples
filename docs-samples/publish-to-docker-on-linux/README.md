# Publish EvoPdf Next ASP.NET Demo to Docker on Linux

This guide explains how to build and run a Docker container for a published ASP.NET Core application using EvoPdf Next on Linux.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-docker-on-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Publish the Demo Application to a Folder | 5 |
| `Sample2.Dockerfile` | Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0 | 31 |
| `Sample3.Dockerfile` | Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample4.Dockerfile` | Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample5.sh` | Build and Run the Container | 1 |
| `Sample6.sh` | Build and Run the Container | 1 |
| `Sample7.txt` | Build and Run the Container | 1 |
| `Sample8.sh` | Building for Linux ARM64 | 5 |
| `Sample9.Dockerfile` | Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0 | 31 |
| `Sample10.Dockerfile` | Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample11.Dockerfile` | Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample12.sh` | Build and Run the ARM64 Container | 1 |
| `Sample13.sh` | Build and Run the ARM64 Container | 1 |
| `Sample14.sh` | Build and Run the ARM64 Container | 1 |

## Publish the Demo Application to a Folder (Sample1.sh)

```bash
# .NET 10, for the Dockerfile with the ASP.NET Core Runtime 10.0 base image
dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net10.0 EvoPdf_Next_AspNetDemo_Linux_net10.0.csproj

# .NET 8, for the Dockerfile with the ASP.NET Core Runtime 8.0 base image
dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net8.0 EvoPdf_Next_AspNetDemo_Linux_net8.0.csproj
```

## Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0 (Sample2.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install EvoPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-x64-net10.0/ .

# Ensure execute permissions for EvoPdf HTML to PDF runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_loadhtml

# Ensure execute permissions for EvoPdf PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "EvoPdf_Next_AspNetDemo_Linux_net10.0.dll"]
```

## Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0 (Sample3.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0

# Install EvoPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-x64-net8.0/ .

# Ensure execute permissions for EvoPdf HTML to PDF runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_loadhtml

# Ensure execute permissions for EvoPdf PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "EvoPdf_Next_AspNetDemo_Linux_net8.0.dll"]
```

## Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0 (Sample4.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy

# Install EvoPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-x64-net8.0/ .

# Ensure execute permissions for EvoPdf HTML to PDF runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_loadhtml

# Ensure execute permissions for EvoPdf PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "EvoPdf_Next_AspNetDemo_Linux_net8.0.dll"]
```

## Build and Run the Container (Sample5.sh)

```bash
docker build -t evopdf-next-demo-image-linux .
```

## Build and Run the Container (Sample6.sh)

```bash
docker run -d -p 27101:27101 --name evopdf-next-demo-app-linux evopdf-next-demo-image-linux
```

## Build and Run the Container (Sample7.txt)

```text
http://localhost:27101
```

## Building for Linux ARM64 (Sample8.sh)

```bash
# .NET 10, for the Dockerfile with the ASP.NET Core Runtime 10.0 base image
dotnet publish -c Release -r linux-arm64 -o publish/linux-arm64-net10.0 EvoPdf_Next_AspNetDemo_Linux.Arm64_net10.0.csproj

# .NET 8, for the Dockerfile with the ASP.NET Core Runtime 8.0 base image
dotnet publish -c Release -r linux-arm64 -o publish/linux-arm64-net8.0 EvoPdf_Next_AspNetDemo_Linux.Arm64_net8.0.csproj
```

## Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0 (Sample9.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install EvoPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net10.0/ .

# Ensure execute permissions for EvoPdf HTML to PDF runtime
RUN chmod +x /app/evopdf_runtimes/linux-arm64/native/evopdf_loadhtml

# Ensure execute permissions for EvoPdf PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-arm64/native/evopdf_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "EvoPdf_Next_AspNetDemo_Linux.Arm64_net10.0.dll"]
```

## Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0 (Sample10.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0

# Install EvoPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net8.0/ .

# Ensure execute permissions for EvoPdf HTML to PDF runtime
RUN chmod +x /app/evopdf_runtimes/linux-arm64/native/evopdf_loadhtml

# Ensure execute permissions for EvoPdf PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-arm64/native/evopdf_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "EvoPdf_Next_AspNetDemo_Linux.Arm64_net8.0.dll"]
```

## Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0 (Sample11.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy

# Install EvoPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net8.0/ .

# Ensure execute permissions for EvoPdf HTML to PDF runtime
RUN chmod +x /app/evopdf_runtimes/linux-arm64/native/evopdf_loadhtml

# Ensure execute permissions for EvoPdf PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-arm64/native/evopdf_pdfprocessor

# Expose the port used by the app
EXPOSE 27101

# Set the ASP.NET Core application to listen on port 27101
ENV ASPNETCORE_URLS=http://+:27101

# Start the application
ENTRYPOINT ["dotnet", "EvoPdf_Next_AspNetDemo_Linux.Arm64_net8.0.dll"]
```

## Build and Run the ARM64 Container (Sample12.sh)

```bash
docker build -t evopdf-next-demo-image-linux-arm64 .
```

## Build and Run the ARM64 Container (Sample13.sh)

```bash
docker build --platform linux/arm64 -t evopdf-next-demo-image-linux-arm64 .
```

## Build and Run the ARM64 Container (Sample14.sh)

```bash
docker run -d --platform linux/arm64 -p 27101:27101 --name evopdf-next-demo-app-linux-arm64 evopdf-next-demo-image-linux-arm64
```
