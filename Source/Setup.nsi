Unicode true
!include MUI2.nsh
!include LogicLib.nsh
!include Sections.nsh
!define APP "Skorpio USB Bridge"
!define EXE "SkorpioUSBBridge.exe"
!define REG "Software\Microsoft\Windows\CurrentVersion\Uninstall\SkorpioUSBBridge"
Name "${APP} 1.1"
OutFile "..\Skorpio-USB-Bridge-1.1-Public-Setup.exe"
InstallDir "$LOCALAPPDATA\Programs\Skorpio USB Bridge"
RequestExecutionLevel user
SetCompressor /SOLID lzma
SetCompressorDictSize 16
BrandingText "Skorpio USB Bridge   •   1.1"
VIProductVersion "1.1.0.0"
VIAddVersionKey "ProductName" "${APP}"
VIAddVersionKey "FileDescription" "Instalador do Skorpio USB Bridge"
VIAddVersionKey "FileVersion" "1.1.0.0"
VIAddVersionKey "LegalCopyright" "Skorpio USB Bridge 2026. MIT license for Bridge source."
!define MUI_ICON "Skorpio.ico"
!define MUI_UNICON "Skorpio.ico"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Skorpio USB Bridge 1.1"
!define MUI_WELCOMEPAGE_TEXT "Envie as leituras do Skorpio X5 por USB para o campo ativo no Windows.$\r$\n$\r$\nFeche a versão anterior antes de continuar. Baixe o Platform-Tools oficial do Google no primeiro uso. O coletor requer depuração USB autorizada.$\r$\n$\r$\nA instalação vale apenas para seu usuário. Na próxima tela, escolha os atalhos e a inicialização automática."
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\${EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "Abrir o Skorpio USB Bridge"
!define MUI_FINISHPAGE_TEXT "Conecte o coletor e autorize a depuração USB neste PC. Quando aparecer USB conectado, clique em um campo de texto e escaneie. O Enter começa desligado."
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH
!insertmacro MUI_LANGUAGE "PortugueseBR"
!macro CheckBridge
  System::Call 'kernel32::OpenMutexW(i 0x100000, i 0, w "Local\SkorpioUSBBridge_v1") p.r0'
  ${If} $0 != 0
    System::Call 'kernel32::CloseHandle(p r0)'
    MessageBox MB_OK|MB_ICONEXCLAMATION "Escolha Sair no ícone do Bridge na bandeja, depois tente novamente." /SD IDOK
    Abort
  ${EndIf}
!macroend
Section "Aplicativo USB" Core
  SectionIn RO
  !insertmacro CheckBridge
  SetShellVarContext current
  SetOutPath "$INSTDIR"
  File "..\Portable\SkorpioUSBBridge.exe"
  File "..\Portable\LEIA-ME.txt"
  File "..\Portable\LICENSE"
  ClearErrors
  ExecWait '"$INSTDIR\${EXE}" --test' $0
  ${If} ${Errors}
  ${OrIf} $0 != 0
    MessageBox MB_OK|MB_ICONSTOP "O autoteste falhou. Confira o .NET Framework e a integridade dos arquivos." /SD IDOK
    Abort
  ${EndIf}
  WriteUninstaller "$INSTDIR\Desinstalar.exe"
  WriteRegStr HKCU "${REG}" "DisplayName" "${APP}"
  WriteRegStr HKCU "${REG}" "DisplayVersion" "1.1.0"
  WriteRegStr HKCU "${REG}" "DisplayIcon" "$INSTDIR\${EXE}"
  WriteRegStr HKCU "${REG}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${REG}" "UninstallString" '"$INSTDIR\Desinstalar.exe"'
  WriteRegDWORD HKCU "${REG}" "NoModify" 1
  WriteRegDWORD HKCU "${REG}" "NoRepair" 1
  CreateShortCut "$SMPROGRAMS\${APP}.lnk" "$INSTDIR\${EXE}"
  Delete "$SMSTARTUP\${APP}.lnk"
  Delete "$DESKTOP\${APP}.lnk"
SectionEnd
Section "Atalho na área de trabalho" Desktop
  CreateShortCut "$DESKTOP\${APP}.lnk" "$INSTDIR\${EXE}"
SectionEnd
Section /o "Iniciar com o Windows, na bandeja" Auto
  CreateShortCut "$SMSTARTUP\${APP}.lnk" "$INSTDIR\${EXE}" "--tray"
SectionEnd
!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${Core} "Instala o aplicativo e o atalho no menu Iniciar. O ADB será selecionado no primeiro uso."
  !insertmacro MUI_DESCRIPTION_TEXT ${Desktop} "Cria um atalho na área de trabalho do usuário atual."
  !insertmacro MUI_DESCRIPTION_TEXT ${Auto} "Ao entrar no Windows, o Bridge ficará ativo na bandeja. Os códigos serão digitados no campo em foco."
!insertmacro MUI_FUNCTION_DESCRIPTION_END
Function .onInit
  SetShellVarContext current
  ${If} ${FileExists} "$SMSTARTUP\${APP}.lnk"
  !insertmacro SelectSection ${Auto}
  ${EndIf}
FunctionEnd
Section "Uninstall"
  !insertmacro CheckBridge
  SetShellVarContext current
  Delete "$SMSTARTUP\${APP}.lnk"
  Delete "$DESKTOP\${APP}.lnk"
  Delete "$SMPROGRAMS\${APP}.lnk"
  Delete "$INSTDIR\${EXE}"
  Delete "$INSTDIR\LEIA-ME.txt"
  ClearErrors
  Delete "$INSTDIR\platform-tools\adb.exe"
  Delete "$INSTDIR\platform-tools\AdbWinApi.dll"
  Delete "$INSTDIR\platform-tools\AdbWinUsbApi.dll"
  ${If} ${Errors}
    MessageBox MB_OK|MB_ICONINFORMATION "O ADB está em uso. Reinicie o Windows e repita a desinstalação para remover os componentes restantes." /SD IDOK
    Abort
  ${EndIf}
  Delete "$INSTDIR\platform-tools\NOTICE.txt"
  RMDir "$INSTDIR\platform-tools"
  Delete "$INSTDIR\LICENSE"
  Delete "$INSTDIR\Desinstalar.exe"
  DeleteRegKey HKCU "${REG}"
  RMDir "$INSTDIR"
SectionEnd
