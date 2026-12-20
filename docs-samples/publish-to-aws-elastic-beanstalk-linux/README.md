# Using EvoPdf Next for .NET in AWS Elastic Beanstalk on Linux

EvoPdf Next for .NET is a library that can be integrated into applications running in AWS Elastic Beanstalk on Linux to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-aws-elastic-beanstalk-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.yaml` | .ebextensions/evopdf.config | 26 |
| `Sample2.conf` | .platform/nginx/conf.d/evopdf.conf | 2 |
| `Sample3.xml` | Include the Files in the Publish Output | 4 |
| `Sample4.sh` | Publish and Package the Application | 1 |

## .ebextensions/evopdf.config (Sample1.yaml)

```yaml
packages:
  yum:
    nss: []
    at-spi2-atk: []
    cairo: []
    pango: []
    dejavu-sans-fonts: []
    dejavu-serif-fonts: []
    dejavu-sans-mono-fonts: []
files:
  "/etc/fonts/local.conf":
    mode: "000644"
    owner: root
    group: root
    content: |
      <fontconfig>
        <alias>
          <family>sans-serif</family>
          <prefer><family>DejaVu Sans</family></prefer>
        </alias>
      </fontconfig>
container_commands:
  01_evopdf_loadhtml:
    command: "chmod +x evopdf_runtimes/linux-x64/native/evopdf_loadhtml"
  02_evopdf_pdfprocessor:
    command: "chmod +x evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor"
```

## .platform/nginx/conf.d/evopdf.conf (Sample2.conf)

```nginx
proxy_read_timeout 300;
client_max_body_size 50M;
```

## Include the Files in the Publish Output (Sample3.xml)

```xml
<ItemGroup>
  <None Include=".ebextensions\**" CopyToPublishDirectory="PreserveNewest" />
  <None Include=".platform\**" CopyToPublishDirectory="PreserveNewest" />
</ItemGroup>
```

## Publish and Package the Application (Sample4.sh)

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```
