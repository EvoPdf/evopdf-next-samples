# Using EvoPdf Next for .NET in AWS Elastic Beanstalk on Windows

EvoPdf Next for .NET is a library that can be integrated into applications running in AWS Elastic Beanstalk on Windows to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-aws-elastic-beanstalk-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Publish and Package the Application | 1 |
| `Sample2.json` | aws-windows-deployment-manifest.json | 15 |

## Publish and Package the Application (Sample1.sh)

```bash
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## aws-windows-deployment-manifest.json (Sample2.json)

```json
{
  "manifestVersion": 1,
  "deployments": {
    "aspNetCoreWeb": [
      {
        "name": "evopdf-app",
        "parameters": {
          "appBundle": "site.zip",
          "iisPath": "/",
          "iisWebSite": "Default Web Site"
        }
      }
    ]
  }
}
```
