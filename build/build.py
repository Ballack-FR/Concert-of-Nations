"""Build the single-player Concert plugin offline with local reference assemblies."""
import argparse
import base64
import gzip
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile


ROOT = Path(__file__).resolve().parents[1]
BUILD = ROOT / "build"
LANGUAGES = "fr en de es it pt pl ru tr ko zh tw".split()
CSC_SHA256 = "74F70927F1A33B1C53778832334822649EB4E46DD19BC3D714C391CFF991447F"
BANNERS_SHA256 = "9D71474931601FBFF73E826F8987A085FA47B6E16A701D0AD573A6FEC3C87660"


def sha256(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest().upper()


def checked(folder, relative, digest):
    path = (folder / relative).resolve()
    if not path.is_relative_to(folder.resolve()) or not path.is_file() or sha256(path) != digest:
        raise SystemExit(f"Missing or incompatible dependency: {relative}")
    return path


def catalogue(destination):
    parts = ["namespace Concert { internal static class Lexiques {",
             "internal static string Encoded(string key) { switch(key) {"]
    baseline = None
    for language in LANGUAGES:
        file = ROOT / "locales" / (language + ".tsv")
        raw = file.read_text(encoding="utf-8").removesuffix("\n")
        keys = set()
        for line in raw.split("\n"):
            key, sep, value = line.partition("\t")
            if not sep or not key or not value.strip() or key in keys:
                raise SystemExit(f"Invalid translation in {file.name}: {key}")
            keys.add(key)
        if baseline is None:
            baseline = keys
        if keys != baseline or len(keys) != 1385:
            raise SystemExit(f"Inconsistent catalogue keys in {file.name}")
        payload = gzip.compress(raw.encode("utf-8"), compresslevel=9, mtime=0)
        encoded = base64.b64encode(payload).decode("ascii")
        parts.append(f'case "{language}":return "{encoded}";')
    parts.append("default:throw new System.ArgumentException(key);} } } }")
    destination.write_text("\n".join(parts), encoding="utf-8")


def references(game, framework):
    lock = (BUILD / "framework.sha256").read_text(encoding="utf-8")
    for line in lock.splitlines():
        digest, name = line.split("  ", 1)
        yield checked(framework, name, digest)
    fingerprints = (BUILD / "build-fingerprints.json").read_text(encoding="utf-8")
    for entry in json.loads(fingerprints):
        yield checked(game, entry["path"], entry["sha256"])


def sources(generated):
    # Keep partial classes in declaration order, including field initializers.
    for name in (BUILD / "sources.txt").read_text(encoding="utf-8").splitlines():
        if name == generated.name:
            yield generated
            continue
        path = (ROOT / name).resolve()
        if path.suffix != ".cs" or not path.is_relative_to(ROOT / "src"):
            raise SystemExit("Invalid source list")
        yield path


def compile_plugin(game, framework, output, banners):
    dotnet = shutil.which("dotnet")
    if not dotnet:
        raise SystemExit("Install the .NET 8.0.101 SDK first")
    csc = checked(Path(dotnet).resolve().parent, "sdk/8.0.101/Roslyn/bincore/csc.dll", CSC_SHA256)
    if output.resolve().is_relative_to(ROOT) or output.resolve().is_relative_to(game.resolve()):
        raise SystemExit("Choose an output folder outside the source tree and game installation")
    target = output / "Concert.dll"
    if target.exists():
        raise SystemExit("Concert.dll already exists. Choose a new output folder.")
    output.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=output.resolve()) as temp:
        work = Path(temp)
        generated = work / "Lexiques.g.cs"
        catalogue(generated)
        flags = ["/nologo", "/target:library", "/out:Concert.dll", "/warnaserror+",
                 "/langversion:7.3", "/nostdlib+", "/deterministic+", "/optimize+",
                 '/resource:"' + str(BUILD / "build-fingerprints.json") + '",build-fingerprints.json']
        if banners:
            asset = checked(ROOT, "assets/concert-banners.rgb", BANNERS_SHA256)
            flags.append(f'/resource:"{asset}",concert-banners.rgb')
        flags.extend(f'/r:"{p}"' for p in references(game, framework))
        flags.extend(f'"{p}"' for p in sources(generated))
        (work / "compile.rsp").write_text("\n".join(flags), encoding="utf-8-sig")
        subprocess.run([dotnet, str(csc), "/noconfig", "@compile.rsp"], cwd=work, check=True,
                       env={**os.environ, "DOTNET_CLI_TELEMETRY_OPTOUT": "1"})
        # Exclusive creation protects existing outputs, even on concurrent builds.
        with (work / "Concert.dll").open("rb") as source, target.open("xb") as dest:
            shutil.copyfileobj(source, dest)
    print(sha256(target), target.name)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", type=Path, required=True, help="HUMANKIND root with BepInEx installed")
    parser.add_argument("--output", type=Path, required=True, help="External folder for Concert.dll")
    parser.add_argument("--framework", type=Path, help="Reference assemblies directory for .NET Framework 4.7.1",
                        default=Path.home() / ".nuget/packages/microsoft.netframework.referenceassemblies.net471"
                                              "/1.0.3/build/.NETFramework/v4.7.1")
    parser.add_argument("--without-banners", action="store_true", help="Use plain panel backgrounds")
    args = parser.parse_args()
    compile_plugin(args.game, args.framework, args.output, not args.without_banners)

