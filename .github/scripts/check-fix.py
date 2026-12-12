"""Run the same Release, CNF and localization checks locally and on the fork."""
import argparse
from collections import Counter
from pathlib import Path
import re
import subprocess
import sys
import tempfile
import zipfile


def diagnostics(tree, language):
    check = tree / "tests" / f"check_{language}_localization.py"
    result = subprocess.run(
        [sys.executable, "-X", "utf8", check], cwd=tree,
        capture_output=True, encoding="utf-8",
    )
    if result.returncode == 0:
        return Counter()
    if result.returncode != 1 or not result.stderr.strip() or "Traceback (" in result.stderr:
        raise RuntimeError(f"{check.name} could not run\n{result.stdout}{result.stderr}")
    # A moved source line still represents the same missing translation.
    return Counter(re.sub(r"^([^:]+):\d+: ", r"\1: ", line)
                   for line in result.stderr.splitlines() if line.strip())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("checkout", type=Path, nargs="?", default=Path.cwd())
    parser.add_argument("--base", default="origin/main", help="upstream reference for existing localization failures")
    args = parser.parse_args()
    tree = args.checkout.resolve()
    base = subprocess.check_output(["git", "merge-base", "HEAD", args.base], cwd=tree, text=True).strip()
    head = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=tree, text=True).strip()
    dirty = subprocess.check_output(["git", "status", "--porcelain"], cwd=tree, text=True)
    print(f"Checkout {tree}\nSource {head}{' (working changes)' if dirty else ''}\nLocalization baseline {base}", flush=True)
    for command in (["dotnet", "build", "src/AmericasLauncher", "-c", "Release"],
                    ["dotnet", "run", "--project", "tests/CnfSettings", "-c", "Release"]):
        subprocess.run(command, cwd=tree, check=True)

    passed = True
    with tempfile.TemporaryDirectory() as temp:
        baseline = Path(temp)
        archive = baseline / "baseline.zip"
        subprocess.run(["git", "archive", "-o", archive, base, "src", "tests"], cwd=tree, check=True)
        with zipfile.ZipFile(archive) as source:
            source.extractall(baseline)
        for language in ("arabic", "persian", "ukrainian"):
            current = diagnostics(tree, language)
            known = diagnostics(baseline, language)
            new = current - known
            print(f"{language}: {(current & known).total()} existing findings, {new.total()} new")
            for finding in new.elements():
                print(f"  {finding}")
            passed &= not new
    return 0 if passed else 1


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    sys.exit(main())
