# Build and Publish Demo Applications

This topic explains how to build and publish the EvoPdf Next ASP.NET demo applications which can be downloaded as a ZIP file from the EvoPdf website. It should be used after completing the Getting Started guide for Windows and the corresponding Getting Started guide for Linux. The topic includes instructions for the Windows, Linux, macOS and Cross-Platform demos, covering both x64 and ARM64 architectures.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/build-and-publish-demo-applications.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Windows x64 | 1 |
| `Sample2.sh` | Windows x64 | 1 |
| `Sample3.sh` | Windows x64 | 2 |
| `Sample4.sh` | Windows ARM64 | 1 |
| `Sample5.sh` | Windows ARM64 | 1 |
| `Sample6.sh` | Windows ARM64 | 2 |
| `Sample7.xml` | Change Target Framework | 3 |
| `Sample8.sh` | Linux x64 | 1 |
| `Sample9.sh` | Linux x64 | 1 |
| `Sample10.sh` | Linux x64 | 2 |
| `Sample11.sh` | Linux ARM64 | 1 |
| `Sample12.sh` | Linux ARM64 | 1 |
| `Sample13.sh` | Linux ARM64 | 2 |
| `Sample14.xml` | Change Target Framework | 3 |
| `Sample15.sh` | Build and Publish | 1 |
| `Sample16.sh` | Build and Publish | 1 |
| `Sample17.sh` | Build and Publish | 2 |
| `Sample18.xml` | Change Target Framework | 3 |
| `Sample19.sh` | Cross-Platform x64 | 1 |
| `Sample20.sh` | Cross-Platform x64 | 1 |
| `Sample21.sh` | Cross-Platform x64 | 2 |
| `Sample22.sh` | Cross-Platform x64 | 1 |
| `Sample23.sh` | Cross-Platform x64 | 2 |
| `Sample24.sh` | Cross-Platform x64 | 1 |
| `Sample25.sh` | Cross-Platform x64 | 2 |
| `Sample26.sh` | Cross-Platform ARM64 | 1 |
| `Sample27.sh` | Cross-Platform ARM64 | 1 |
| `Sample28.sh` | Cross-Platform ARM64 | 2 |
| `Sample29.sh` | Cross-Platform ARM64 | 1 |
| `Sample30.sh` | Cross-Platform ARM64 | 2 |
| `Sample31.xml` | Change Target Framework | 3 |
| `Sample32.xml` | Limit to a Specific Platform | 3 |
| `Sample33.xml` | Limit to a Specific Platform | 3 |

## Windows x64 (Sample1.sh)

```bash
dotnet build -c Release -r win-x64 EvoPdf_Next_AspNetDemo_Windows_net10.0.csproj
```

## Windows x64 (Sample2.sh)

```bash
dotnet publish -c Release -r win-x64 -o publish/windows-x64-net10.0 EvoPdf_Next_AspNetDemo_Windows_net10.0.csproj
```

## Windows x64 (Sample3.sh)

```bash
cd publish/windows-x64-net10.0
dotnet EvoPdf_Next_AspNetDemo_Windows_net10.0.dll
```

## Windows ARM64 (Sample4.sh)

```bash
dotnet build -c Release -r win-arm64 EvoPdf_Next_AspNetDemo_Windows.Arm64_net10.0.csproj
```

## Windows ARM64 (Sample5.sh)

```bash
dotnet publish -c Release -r win-arm64 -o publish/windows-arm64-net10.0 EvoPdf_Next_AspNetDemo_Windows.Arm64_net10.0.csproj
```

## Windows ARM64 (Sample6.sh)

```bash
cd publish/windows-arm64-net10.0
dotnet EvoPdf_Next_AspNetDemo_Windows.Arm64_net10.0.dll
```

## Change Target Framework (Sample7.xml)

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Linux x64 (Sample8.sh)

```bash
dotnet build -c Release -r linux-x64 EvoPdf_Next_AspNetDemo_Linux_net10.0.csproj
```

## Linux x64 (Sample9.sh)

```bash
dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net10.0 EvoPdf_Next_AspNetDemo_Linux_net10.0.csproj
```

## Linux x64 (Sample10.sh)

```bash
cd publish/linux-x64-net10.0
dotnet EvoPdf_Next_AspNetDemo_Linux_net10.0.dll
```

## Linux ARM64 (Sample11.sh)

```bash
dotnet build -c Release -r linux-arm64 EvoPdf_Next_AspNetDemo_Linux.Arm64_net10.0.csproj
```

## Linux ARM64 (Sample12.sh)

```bash
dotnet publish -c Release -r linux-arm64 -o publish/linux-arm64-net10.0 EvoPdf_Next_AspNetDemo_Linux.Arm64_net10.0.csproj
```

## Linux ARM64 (Sample13.sh)

```bash
cd publish/linux-arm64-net10.0
dotnet EvoPdf_Next_AspNetDemo_Linux.Arm64_net10.0.dll
```

## Change Target Framework (Sample14.xml)

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Build and Publish (Sample15.sh)

```bash
dotnet build -c Release -r osx-arm64 EvoPdf_Next_AspNetDemo_MacOS_net10.0.csproj
```

## Build and Publish (Sample16.sh)

```bash
dotnet publish -c Release -r osx-arm64 -o publish/macos-net10.0 EvoPdf_Next_AspNetDemo_MacOS_net10.0.csproj
```

## Build and Publish (Sample17.sh)

```bash
cd publish/macos-net10.0
dotnet EvoPdf_Next_AspNetDemo_MacOS_net10.0.dll
```

## Change Target Framework (Sample18.xml)

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Cross-Platform x64 (Sample19.sh)

```bash
dotnet build -c Release EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Cross-Platform x64 (Sample20.sh)

```bash
dotnet publish -c Release -o publish/portable-net10.0 EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Cross-Platform x64 (Sample21.sh)

```bash
cd publish/portable-net10.0
dotnet EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.dll
```

## Cross-Platform x64 (Sample22.sh)

```bash
dotnet publish -c Release -r win-x64 -o publish/multiplatform-windows-x64-net10.0 EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Cross-Platform x64 (Sample23.sh)

```bash
cd publish/multiplatform-windows-x64-net10.0
dotnet EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.dll
```

## Cross-Platform x64 (Sample24.sh)

```bash
dotnet publish -c Release -r linux-x64 -o publish/multiplatform-linux-x64-net10.0 EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Cross-Platform x64 (Sample25.sh)

```bash
cd publish/multiplatform-linux-x64-net10.0
dotnet EvoPdf_Next_AspNetDemo_MultiPlatform_net10.0.dll
```

## Cross-Platform ARM64 (Sample26.sh)

```bash
dotnet build -c Release EvoPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.csproj
```

## Cross-Platform ARM64 (Sample27.sh)

```bash
dotnet publish -c Release -r win-arm64 -o publish/multiplatform-windows-arm64-net10.0 EvoPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.csproj
```

## Cross-Platform ARM64 (Sample28.sh)

```bash
cd publish/multiplatform-windows-arm64-net10.0
dotnet EvoPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.dll
```

## Cross-Platform ARM64 (Sample29.sh)

```bash
dotnet publish -c Release -r linux-arm64 -o publish/multiplatform-linux-arm64-net10.0 EvoPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.csproj
```

## Cross-Platform ARM64 (Sample30.sh)

```bash
cd publish/multiplatform-linux-arm64-net10.0
dotnet EvoPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.dll
```

## Change Target Framework (Sample31.xml)

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Limit to a Specific Platform (Sample32.xml)

```xml
<PropertyGroup>
  <RuntimeIdentifier>win-x64</RuntimeIdentifier>
</PropertyGroup>
```

## Limit to a Specific Platform (Sample33.xml)

```xml
<PropertyGroup>
  <RuntimeIdentifier>linux-x64</RuntimeIdentifier>
</PropertyGroup>
```
