# Install the EvoPdf Next Self-hosted Service on Windows

This topic shows how to run, install, update and uninstall the EvoPdf Next Self-hosted Service on Windows 10, Windows 11 and Windows Server, x64 and ARM64. The commands are run in PowerShell, in the folder of the service.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/install-the-service-on-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.ps1` | Try the Service Without Installing It | 1 |
| `Sample2.ps1` | Install the Service to Start with the System | 1 |
| `Sample3.ps1` | Install the Service for Your Account | 1 |
| `Sample4.ps1` | Start, Stop and Check the Service | 4 |
| `Sample5.ps1` | Install a Newer Version | 2 |
| `Sample6.ps1` | Uninstall the Service | 2 |
| `Sample7.ps1` | Several Services on One Machine | 4 |
| `Sample8.ps1` | When Windows Refuses the Script | 1 |

## Try the Service Without Installing It (Sample1.ps1)

```powershell
.\manage.ps1 run
```

## Install the Service to Start with the System (Sample2.ps1)

```powershell
.\manage.ps1 install -Mode server
```

## Install the Service for Your Account (Sample3.ps1)

```powershell
.\manage.ps1 install -Mode user
```

## Start, Stop and Check the Service (Sample4.ps1)

```powershell
.\manage.ps1 status
.\manage.ps1 stop
.\manage.ps1 start
.\manage.ps1 list
```

## Install a Newer Version (Sample5.ps1)

```powershell
.\manage.ps1 stop -All
.\manage.ps1 start -All
```

## Uninstall the Service (Sample6.ps1)

```powershell
.\manage.ps1 uninstall
.\manage.ps1 uninstall -Purge
```

## Several Services on One Machine (Sample7.ps1)

```powershell
.\manage.ps1 install -Mode server -Instance reports -Port 8441
.\manage.ps1 status -Instance reports
.\manage.ps1 stop -Instance reports
.\manage.ps1 uninstall -Instance reports
```

## When Windows Refuses the Script (Sample8.ps1)

```powershell
powershell -ExecutionPolicy Bypass -File .\manage.ps1 install -Mode server
```
