# Install the EvoPdf Next Self-hosted Service on Linux

This topic shows how to run, install, update and uninstall the EvoPdf Next Self-hosted Service on a 64-bit Linux distribution with systemd, x64 or ARM64. The commands are run in a terminal, in the folder of the service.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/install-the-service-on-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Try the Service Without Installing It | 1 |
| `Sample2.sh` | Install the Service to Start with the System | 1 |
| `Sample3.sh` | Install the Service for Your Account | 1 |
| `Sample4.sh` | Start, Stop and Check the Service | 4 |
| `Sample5.sh` | Install a Newer Version | 2 |
| `Sample6.sh` | Uninstall the Service | 2 |
| `Sample7.sh` | Several Services on One Machine | 4 |

## Try the Service Without Installing It (Sample1.sh)

```bash
./manage.sh run
```

## Install the Service to Start with the System (Sample2.sh)

```bash
sudo ./manage.sh install --mode=server
```

## Install the Service for Your Account (Sample3.sh)

```bash
./manage.sh install --mode=user
```

## Start, Stop and Check the Service (Sample4.sh)

```bash
./manage.sh status
./manage.sh stop
./manage.sh start
./manage.sh list
```

## Install a Newer Version (Sample5.sh)

```bash
./manage.sh stop --all
./manage.sh start --all
```

## Uninstall the Service (Sample6.sh)

```bash
./manage.sh uninstall
./manage.sh uninstall --purge
```

## Several Services on One Machine (Sample7.sh)

```bash
sudo ./manage.sh install --mode=server --instance=reports --port=8441
./manage.sh status --instance=reports
sudo ./manage.sh stop --instance=reports
sudo ./manage.sh uninstall --instance=reports
```
