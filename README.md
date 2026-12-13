# warp-release

DiceRoller is a .NET 10 console app that rolls two dice.

## Download and run

Download the archive for your platform from **Releases**:

- Windows x64: `diceroller-win-x64.zip`
- Linux x64: `diceroller-linux-x64.tar.gz`
- macOS ARM64 (Apple Silicon): `diceroller-osx-arm64.tar.gz`

These are self-contained builds and do not require a separately installed .NET
runtime. Extract the archive and run the executable for your platform:

- Windows: run `DiceRoller.exe`.
- Linux: run `./DiceRoller` from the extracted directory.
- macOS Apple Silicon: run `./DiceRoller` from the extracted directory.

The Linux and macOS packages are only for their listed architectures.

## Publish output comparison

Measured on Windows x64 with .NET SDK 10.0.405. Directory sizes are the total
size of all files in each publish folder; results vary by SDK and platform.

| Publish mode | Files | Directory size |
| --- | ---: | ---: |
| Framework-dependent (`bin/dependent`) | 5 | 180,526 bytes (0.17 MiB) |
| Self-contained (`bin/standalone`) | 192 | 80,597,850 bytes (76.86 MiB) |
| Single-file (`bin/single`) | 1 | 73,553,623 bytes (70.15 MiB) |
