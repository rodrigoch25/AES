# AES

Custom trader and quest mod for SPT, featuring Anastasia, Evelyn and Svetlana.

## Repository contents

- `AddTraderWithAssortJson.cs`: mod metadata, trader registration, assortments and WTT quest integration.
- `AddCustomTraderHelper.cs`: trader database and localization helpers.
- `db/`: trader data, quest definitions, images and translated game text.

The current repository metadata declares AES **0.7.9** for SPT **~4.1.0** (built and checked against 4.1.6). It requires **WTT-CommonLib 3.x** (the SPT 4.1 line); VCQL is not required.

## Installation

Use the [published releases](https://github.com/Dono1402/AES/releases) and match the package to your SPT version. Keep the packaged `db/` resources with the mod. Release compatibility is version-specific.

## Source and language

Technical documentation, identifiers and comments use English. Language-specific quest and game localization files intentionally retain their respective languages. Do not replace localization data with English-only text.

## Building

The SPT 4.1 server libraries and WTT-ServerCommonLib come from NuGet, so no local SPT install is needed. You need the .NET 10 SDK.

```bash
# Writes dist/AES-<version>-SPT-4.1.6.zip containing SPT/user/mods/AES (AES.dll + db/)
dotnet build AES.csproj -c Release

# Optional: also copy straight into a local install
dotnet build AES.csproj -c Release -p:SPT_DIR="C:/SPT/SPT"
```

AES is server-only; there is no BepInEx client plugin. WTT-CommonLib must be installed separately (server and client parts).
