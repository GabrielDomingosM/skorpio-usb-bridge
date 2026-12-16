# Build from source

Requirements: Windows with .NET Framework 4.x C# compiler and NSIS 3.11 or compatible. No Google binaries are required for compilation or the software self-test.

From the repository root in a command prompt:

```bat
mkdir Portable
copy LICENSE Portable\LICENSE
copy docs\LEIA-ME.txt Portable\LEIA-ME.txt
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:Source\Skorpio.ico /out:Portable\SkorpioUSBBridge.exe /r:System.Drawing.dll /r:System.Windows.Forms.dll Source\Bridge.cs
start "" /wait Portable\SkorpioUSBBridge.exe --test
echo %ERRORLEVEL%
makensis.exe /INPUTCHARSET UTF8 Source\Setup.nsi
```

Use Framework instead of Framework64 on a 32-bit host. The self-test must exit with code 0. Leave the Google files out of public archives and obtain them from the official Platform-Tools download at first use. The source also compiles with Mono C# 6.12; Windows APIs require Windows to run the UI.

For a portable release, archive the contents of Portable (before any local Platform-Tools configuration).
