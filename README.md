# warp-release

DiceRoller is a .NET 10 console app that rolls two dice.

## Publish output comparison

Measured on Windows x64 with .NET SDK 10.0.405. Directory sizes are the total
size of all files in each publish folder; results vary by SDK and platform.

| Publish mode | Files | Directory size |
| --- | ---: | ---: |
| Framework-dependent (`bin/dependent`) | 5 | 180,526 bytes (0.17 MiB) |
| Self-contained (`bin/standalone`) | 192 | 80,597,850 bytes (76.86 MiB) |
| Single-file (`bin/single`) | 1 | 73,553,623 bytes (70.15 MiB) |
