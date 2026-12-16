# Skorpio USB Bridge

[English](README.md)

Use o coletor Android Datalogic Skorpio X5 como entrada de códigos de barras via USB no Windows. Basta clicar no campo desejado e escanear.

## Instalação

1. Utilize Windows 10 ou 11 com .NET Framework 4.x. Baixe o instalador ou ZIP portátil em Releases quando estiver disponível.
2. Baixe o [Android SDK Platform-Tools](https://developer.android.com/tools/releases/platform-tools?hl=pt-br) diretamente do Google, leia os termos e extraia o ZIP completo.
3. Abra o aplicativo e selecione o `adb.exe` oficial quando solicitado. Os arquivos necessários e os avisos de licença são copiados para a pasta `platform-tools` do Bridge. É uma configuração inicial.
4. Conecte um único coletor com cabo USB de dados. Com autorização da TI ou do proprietário, habilite a depuração USB e autorize apenas computadores confiáveis.
5. Abra o Scan Demo no coletor, aguarde **USB connected**, clique no Bloco de Notas e faça uma leitura de teste.

O aplicativo tem reconexão, pausa, bandeja, Enter opcional e contagem de envios. O instalador oferece atalho na área de trabalho e inicialização opcional com o Windows.

## Compatibilidade

O protótipo e a v1.0 funcionaram no Skorpio X5 com código numérico via USB. A edição pública 1.1 compilou e passou por autotestes de software, mas ainda requer teste no Windows com equipamento real, incluindo a seleção inicial do ADB. Outros modelos e formatos industriais não foram validados.

Aceita textos decodificados de 1 a 256 caracteres, letras ASCII, dígitos, ponto, barra, hífen e sublinhado. Os demais caracteres são descartados. O próprio coletor precisa suportar a simbologia.

Depende dos logs internos `DL-GenericEVLScanner` do firmware, da depuração USB e do driver ADB. Atualizações podem interromper a compatibilidade. Aplicativos elevados podem rejeitar a digitação simulada. O instalador e o executável não possuem assinatura digital.

## Uso responsável

- Pause antes de usar senhas, terminais e telas sensíveis. O destino é o campo com foco de teclado.
- Valide o ERP com Enter desativado. Evite mudar de campo durante uma leitura.
- Não há histórico próprio de códigos; o Android pode mantê-los no log. Não compartilhe logs, etiquetas reais ou números de série ao relatar problemas.
- Use a depuração USB apenas em estações autorizadas e revogue-a quando desnecessária.

Projeto comunitário independente da Datalogic e do Google. O código e os recursos próprios usam a licença MIT. O SDK é baixado separadamente do Google e mantém suas licenças. Veja [compilação](BUILD.md) e [testes](docs/TESTING.md).
