# Building Concert

Run these commands from the source root on Windows in PowerShell. Use Python 3.12 and the .NET SDK 8.0.101 on your PATH. The compiler targets C# 7.3 and .NET Framework 4.7.1. Install the reference package `Microsoft.NETFramework.ReferenceAssemblies.net471` version 1.0.3 in your NuGet cache or pass the directory containing its `mscorlib.dll` and `Facades` with `--framework`.

Use your own compatible [installation](../INSTALL.md) of HUMANKIND with BepInEx. Select the game folder containing `Humankind_Data` and `BepInEx`. Choose a fresh output folder outside the game and source trees.

```powershell
$game = Read-Host "HUMANKIND folder"
$output = Read-Host "New output folder"
python -B build/build.py --game "$game" --output "$output"
```

The build produces `Concert.dll` and reports its SHA-256 digest. It does not install plugins, restore packages or start the game. To check reproducibility, build a second copy of this source tree in another location with the same tool versions and compare the reported digests.

* `framework.sha256` pins the reference assemblies. `build-fingerprints.json` pins the 20 game and loader libraries. For a reproducible build, supply the original Windows x64 BepInEx 5.4.21.0 files in a separate reference tree. Players can use any listed runtime package. The runtime keeps the 18 game checks and the bundled HarmonyX check, and recognises the additional BepInEx binaries listed in `src/Core/Diagnostics.cs`. If a check fails, verify the dependencies and keep your originals.
* `sources.txt` preserves compilation order across partial classes. The compiler receives a freshly generated `Lexiques.g.cs` built from the twelve UTF-8 TSV files in `locales`. Keep the same keys in each language.
* The default build embeds the 22 illustrations from `assets/concert-banners.rgb`. To compile without them, append `--without-banners`. This produces a different binary with plain backgrounds.

