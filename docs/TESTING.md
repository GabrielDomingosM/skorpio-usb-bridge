# Manual test plan

Use synthetic barcodes in Notepad on a trusted test PC.

| Scenario | Expected |
|---|---|
| Clean installation, no ADB | First-run prompt requests the official extracted Platform-Tools folder |
| Reopen program | No repeated path selection |
| One authorized USB device | Ready indicator; scan enters focused field |
| Two identical scans | Both arrive once |
| Leading zero and ASCII letters | Characters preserved |
| Switch between different apps between scans | Each scan enters the currently focused field |
| Pause / resume | Paused scans ignored; resume works |
| Enter disabled / enabled | Optional newline or submission only when enabled |
| Disconnect then reconnect | Ready returns; no stale scan replay |
| Wi-Fi disabled | USB still works |
| Startup option enabled | Bridge starts in the tray at logon |
| Uninstall | Bridge and its own shortcuts are removed |

Record pass/fail, Windows version, device model and firmware. Do not use real production codes. Automated self-tests cover parsing, selected focus comparisons and SendInput structure/flags. They do not exercise real keyboard injection or device transport.
