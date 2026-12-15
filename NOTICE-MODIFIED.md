# Modified build, not the official Mods of Mistria Installer

This is a modified version of the Mods of Mistria Installer (MOMI), originally
by Garethp: https://github.com/Garethp/Mods-of-Mistria-Installer

It is not the official release and is not supported by the upstream author.
Do not report problems with it upstream.

- Based on: upstream v0.18.0 (commit b1c9153)
- This build: 0.18.0-mt.1 (`--version`, startup banner, in-game MMAPI version label)
- Date of the changes: 2026-12-15
- Licence: GNU General Public License v3.0, unchanged (`LICENCE.txt`). As GPL-3.0
  requires, this source and its changes are available under the same licence.

## Changes

1. Archive root prefix detection (`ModsOfMistriaInstallerLib/Utils/ArchiveLayout.cs`,
   `Seam/ZipPristineSource.cs`, `Utils/ZipFileModifier.cs`): game 1.0.9 stores the
   `assets.zip` entries at the archive root (`gml/`, `fiddle/`) instead of under
   `assets/`. MOMI still addresses files as `assets/<path>` and translates only
   when reading or writing the archive, using the layout of the archive it opens.
   Archives of older game builds behave as before.
2. Identity: informational version `0.18.0-mt.1` (`InstallerVersion.Display()`),
   a "modified build" line in the startup banner, this file. The numeric file
   version stays `0.18.0`, so mods that ask for `minInstallerVersion` 0.18.0 still install.

The GML checker (`momi-gml-check`) bundled in the binaries is the unmodified
upstream v0.18.0 checker, taken from the official release binaries.
