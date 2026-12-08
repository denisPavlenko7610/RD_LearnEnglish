# LE-003 Save Backup and Recovery

## Slot inventory

`EnglishBootstrap` creates `SaveStore` at `Application.persistentDataPath/EnglishEveryday` unless a test-only save directory override is set. The production slots are:

| Slot | File | DTO | Version |
|---|---|---|---:|
| `adult-english-v1` | `adult-english-v1.json` | `ProfileDocument` | 1 |
| `settings-v1` | `settings-v1.json` | `AppSettings` | 1 |

`RD.Save` uses `UnityJsonSaveSerializer` (`JsonUtility`) and appends `.json` to the validated slot ID. `FileSaveStorage` keeps a `.bak` recovery copy when replacing an existing primary file and uses temporary files during atomic writes. Do not edit the linked `RD.Save` sources for project-specific recovery.

On this Windows installation, `Application.persistentDataPath` resolves under `%USERPROFILE%\AppData\LocalLow\DefaultCompany\English Everyday`; the active save directory is its `EnglishEveryday` child. The live directory contained `adult-english-v1.json` and `adult-english-v1.json.bak`; it contained neither `settings-v1.json` nor `settings-v1.json.bak` when inspected on 8 December 2026.

## Backup captured

The two existing profile files were copied byte-for-byte to `%USERPROFILE%\AppData\LocalLow\DefaultCompany\English Everyday\Backups\LE-003-20261208`. SHA-256 matched source and copy for both files. The source files remain in the active slot and were not modified. No real settings file existed to copy; do not treat a fixture or the default theme as a backup of user settings.

The `fixtures` directory contains synthetic, anonymous v1 JSON pairs for empty and populated states. They contain no copied user data. `AnonymousSaveFixturesLoadFromSeparateCopies` copies each pair into a unique `TestResults/saves/LE-003` directory and loads it through `ProfileRepository` and `SettingsRepository`; the temporary test copies are removed after the test. The captured live profile primary was also loaded read-only through `RD.Save` as a `ProfileDocument` v1; no profile values were written back.

## Restore the captured profile

Close the Player before restoring. This backup contains only the profile primary and its `.bak`, not settings. First copy any current profile files into a new recovery directory, then copy the two captured files back without deleting anything:

```powershell
$base = Join-Path (Join-Path $env:USERPROFILE 'AppData\LocalLow\DefaultCompany') 'English Everyday'
$save = Join-Path $base 'EnglishEveryday'
$backup = Join-Path (Join-Path $base 'Backups') 'LE-003-20261208'
$rollback = Join-Path (Join-Path $base 'Backups') ("BeforeRestore-" + (Get-Date -Format 'yyyyMMdd-HHmmss'))
if (Test-Path -LiteralPath $rollback) {
    throw 'Rollback directory already exists; choose a new name before restoring.'
}
New-Item -ItemType Directory -Path $rollback
foreach ($name in 'adult-english-v1.json', 'adult-english-v1.json.bak') {
    $current = Join-Path $save $name
    if (Test-Path -LiteralPath $current) {
        Copy-Item -LiteralPath $current -Destination $rollback
    }
}
Copy-Item -LiteralPath (Join-Path $backup 'adult-english-v1.json') -Destination $save
Copy-Item -LiteralPath (Join-Path $backup 'adult-english-v1.json.bak') -Destination $save
```

Verify the restored files against their SHA-256 hashes before launching the app. Never copy a synthetic fixture over a live slot. If a settings backup becomes available later, back it up and restore it separately; absent settings currently use application defaults.