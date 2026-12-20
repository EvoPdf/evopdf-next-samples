# Licensing for EvoPdf Next

By default, the EvoPdf Next library runs in demo mode, which adds an evaluation message to the generated documents and images. To use the library in licensed mode, you need to install a license key in your application.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/licensing-for-evopdf-next.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Setting the Global License Key | 3 |

## Setting the Global License Key (Sample1.cs)

```csharp
// Set the license key received after purchase to use the converter in licensed mode.
// Leave it unset to use the library in demo mode.
Licensing.LicenseKey = "your-license-key";
```
