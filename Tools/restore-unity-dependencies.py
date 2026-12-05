"""Restore licensed local dependencies from a matching ProjectGear copy."""

import argparse
from filecmp import cmp
from pathlib import Path
from shutil import copyfile


def main():
    tools = Path(__file__).resolve().parent
    project = tools.parent
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", type=Path, help="Root of a working ProjectGear copy")
    args = parser.parse_args()
    source = args.source.resolve()
    version_file = Path("ProjectSettings/ProjectVersion.txt")
    if source == project:
        parser.error("The source must be a separate working copy or dependency bundle.")
    if not (source / version_file).is_file():
        parser.error("The source is missing ProjectSettings/ProjectVersion.txt.")
    if (source / version_file).read_text() != (project / version_file).read_text():
        parser.error("The source and destination must use the same Unity editor version.")

    inventory = (tools / "unity-dependencies.txt").read_text(encoding="utf-8")
    paths = [Path(line) for line in inventory.splitlines() if line]
    missing = [path.as_posix() for path in paths if not (source / path).is_file()]
    if missing:
        parser.error("Source files missing:\n  " + "\n  ".join(missing))

    conflicts = []
    pending = []
    for path in paths:
        destination = project / path
        if not destination.exists():
            pending.append(path)
        elif not destination.is_file() or not cmp(source / path, destination, shallow=False):
            conflicts.append(path.as_posix())
    if conflicts:
        parser.error("Move these differing destination files aside before retrying:\n  " + "\n  ".join(conflicts))

    for path in pending:
        destination = project / path
        destination.parent.mkdir(parents=True, exist_ok=True)
        copyfile(source / path, destination)
    print(f"Copied {len(pending)} dependency files. {len(paths) - len(pending)} were already present.")


if __name__ == "__main__":
    main()
