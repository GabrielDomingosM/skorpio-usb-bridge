# Skorpio USB Bridge

[Português (Brasil)](README.pt-BR.md)

Use a Datalogic Skorpio X5 Android mobile computer as a USB barcode input device for Windows. Scan a label on the handheld and its decoded text is typed into the active Windows field.

```mermaid
flowchart LR
    A[Skorpio X5] -->|USB / ADB| B[Bridge]
    B -->|SendInput| C[Active Windows field]
```

This is an independent community project. It is not affiliated with Datalogic or Google. The handheld remains an Android device; the bridge reads scanner diagnostics, so USB debugging is required.

## Getting started

1. Use Windows 10 or 11 with .NET Framework 4.x. Download the setup or portable ZIP from the repository's Releases when available.
2. Obtain [Android SDK Platform-Tools](https://developer.android.com/tools/releases/platform-tools) directly from Google, review its terms, and extract the complete Windows ZIP.
3. Install or extract the Bridge into a writable folder. Start `SkorpioUSBBridge.exe` and select the official `adb.exe` when prompted. The Bridge copies the necessary files and notices into its own `platform-tools` folder. This is a one-time setup.
4. Connect one Skorpio X5 over a data-capable USB cable. With appropriate authorization, enable developer options and USB debugging on the handheld. Accept the debugging prompt only on a trusted computer.
5. Open the handheld's Scan Demo. Wait for **USB connected**, click a field in Notepad and scan. Test with a harmless label first.

After configuration, this works over USB without Wi-Fi or Internet. The installer offers a desktop shortcut and optional startup in the notification area. The Bridge can pause/resume, reconnect and append Enter (off by default). No destination-window selection is required.

## Compatibility and limitations

| Item | Evidence |
|---|---|
| Skorpio X5 + Windows + USB ADB | Original prototype and v1.0 confirmed by its operator |
| Numeric barcode in a Windows text field | Confirmed in the original physical-device test |
| v1.1 public packaging | Compiled and software self-tests run; first-run Platform-Tools selection, installer and hardware need Windows validation |
| Other handhelds, industrial label formats, QR | Unverified |

Supported decoded text: 1–256 characters, ASCII letters, digits, dot, slash, hyphen and underscore. Leading zeros are preserved. Other characters are rejected. Physical symbology support depends on the handheld's configuration.

The Bridge currently uses `adb -d logcat` and the internal `DL-GenericEVLScanner` log format. Firmware or permission changes may break it. One USB ADB device should be connected at a time. A USB ADB driver may be required. Elevated Windows applications may reject generated keyboard input. The Bridge and installer are unsigned.

## Safety and privacy

- Enable USB debugging only with the device owner's authorization. Revoke access when it is no longer needed.
- The Bridge targets the active keyboard field, including sensitive screens. Pause before entering passwords, using terminals or switching fields during a scan. It discards a scan if focus changes during its immediate delivery check; this cannot guarantee identification of every internal application field.
- Keep Enter disabled until you have validated the receiving application. A sent event is not confirmation that the ERP accepted it.
- The Bridge does not store a barcode history or transmit scans over a network. Android may retain them in its logs.
- Do not include actual production labels, serial numbers, logs containing private data or credentials in bug reports.

## Build

See [BUILD.md](BUILD.md) for source build commands and [manual test plan](docs/TESTING.md). The public distribution deliberately excludes Google's SDK binaries; download Platform-Tools from its official source. The MIT license applies to the original Bridge source and assets only. Third-party components retain their own licenses.

Report issues with model, Android/firmware version, Bridge version, and a synthetic test barcode.
