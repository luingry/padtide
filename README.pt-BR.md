<p align="center">
  <img src="assets/padtide.png" width="112" height="112" alt="Ícone do PadTide" />
</p>

<h1 align="center">PadTide</h1>

<p align="center">
  <strong>A bateria do seu GameSir Nova 2 Lite, sempre à vista no Windows.</strong><br />
  Um pequeno controle na tela que enche e esvazia junto com o de verdade.
</p>

<p align="center">
  <a href="https://github.com/luingry/padtide/releases/latest"><img src="https://img.shields.io/github/v/release/luingry/padtide?style=flat-square&label=release&color=FF9B78" alt="Última versão" /></a>
  <img src="https://img.shields.io/badge/SwissTechKnife-m%C3%B3dulo-E8743C?style=flat-square" alt="Também é um módulo do SwissTechKnife" />
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Windows 10 | 11" />
  <img src="https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=flat-square" alt=".NET Framework 4.8" />
  <img src="https://img.shields.io/badge/idioma-Portugu%C3%AAs-555?style=flat-square" alt="Português" />
  <img src="https://img.shields.io/badge/licen%C3%A7a-MIT-555?style=flat-square" alt="Licença MIT" />
</p>

<p align="center">
  <a href="https://github.com/luingry/padtide/releases/latest"><b>⬇ Baixar para Windows</b></a>
  &nbsp;·&nbsp;
  <a href="#como-usar">Como usar</a>
  &nbsp;·&nbsp;
  <a href="#módulo-do-swisstechknife">Módulo do SwissTechKnife</a>
  &nbsp;·&nbsp;
  <a href="#para-desenvolvedores">Para desenvolvedores</a>
  &nbsp;·&nbsp;
  <a href="README.md">Read in English</a>
</p>

<p align="center">
  <img src="docs/widget.png" width="520" alt="Widget em forma de controle mostrando 65%, um raio de carregamento e, com o contorno amarelo, 9%" />
</p>

## Por quê

O controle sem fio não mostra no Windows quanto de bateria ainda tem. Você descobre quando ele desliga no meio da partida.

Com o PadTide, você liga o controle e o percentual aparece em um pequeno widget na tela e na área de notificação. Desligou, o widget some e fica só o ícone. Não precisa abrir nem configurar nada.

- **Bateria em tempo real:** o percentual é atualizado a cada 5 segundos, e o contorno do controle enche até o nível da bateria.
- **Aviso de bateria baixa:** abaixo de 15%, o contorno do widget fica amarelo.
- **Carregando:** com o controle no cabo, um raio aparece no lugar do percentual e a água se move. Pelo cabo o controle não informa o nível, então a água fica na última leitura feita sem fio.
- **Discreto:** por padrão, o widget fica com 50% de opacidade. Você escolhe a opacidade e o tamanho, de 30 a 100 px.
- **Leve:** um único programa pequeno. Com o controle desligado, ele fica parado até o Windows avisar que o controle voltou.
- **Sempre atualizado:** quando sai uma versão nova, ele pergunta e se atualiza sozinho.

## Começando

1. Baixe o `PadTide-Setup-x.y.z.exe` na [página de versões](https://github.com/luingry/padtide/releases/latest).
2. Abra o arquivo. A instalação leva poucos segundos e não pede senha de administrador.
3. Ligue o controle. O widget aparece no canto inferior direito da tela.

O instalador ainda não tem assinatura digital, então o Windows pode mostrar um aviso do SmartScreen. Nesse caso, clique em **Mais informações** e depois em **Executar assim mesmo**.

Você não precisa do GameSir Connect instalado.

## Como usar

| Você quer… | Faça assim |
|---|---|
| Mudar o widget de lugar | Arraste o widget. Ele sempre fica inteiro dentro do monitor, e você pode levá-lo para outro |
| Abrir as configurações | Clique duas vezes no widget ou clique no ícone da área de notificação |
| Iniciar junto com o Windows | Ative **Iniciar com o Windows** nas configurações |
| Procurar uma versão nova | Clique em **Verificar** nas configurações |
| Fechar o programa | Clique com o botão direito no ícone da área de notificação e escolha **Encerrar** |

<p align="center">
  <img src="docs/settings.png" width="360" alt="Tela de configurações do PadTide com ajustes de opacidade e tamanho. A água ao fundo sobe até o nível da bateria" />
</p>

A água ao fundo das configurações sobe até o nível real da bateria.

## Módulo do SwissTechKnife

O PadTide também é um módulo do [SwissTechKnife](https://github.com/luingry/SwissTechKnife), o app que reúne pequenas ferramentas para Windows. Abra o SwissTechKnife → **Módulos** → **PadTide** → **Instalar**.

O SwissTechKnife passa a iniciar, atualizar e encerrar o PadTide por você, e copia suas preferências da versão instalada na primeira vez. Se as duas versões estiverem abertas, o módulo espera a outra fechar.

No módulo, o ícone da área de notificação é o do próprio PadTide, sem o percentual, que continua no widget.

## Onde ficam seus dados

As preferências ficam em `%APPDATA%\PadTide`, ou na pasta de dados do módulo, no SwissTechKnife. O PadTide só acessa a internet para procurar e baixar atualizações.

## Bom saber

**O ícone não aparece na barra de tarefas. E agora?**
O Windows esconde ícones novos na setinha `^` ao lado do relógio. Arraste o ícone do PadTide para a barra ou ative-o em **Configurações do Windows > Personalização > Barra de tarefas > Outros ícones da bandeja do sistema**.

**Como abro as configurações com o controle desligado?**
Clique no ícone do PadTide na área de notificação.

**O percentual parece ter mudado de repente. É normal?**
O PadTide mostra o número que o próprio controle informa, e esse valor pode oscilar.

## Requisitos

- Windows 10 ou 11. O .NET Framework 4.8 já faz parte do Windows.
- GameSir Nova 2 Lite conectado pelo **dongle 2.4G**.

Com o cabo, o PadTide mostra o raio de carregamento, sem o percentual. Pelo Bluetooth, ele ainda não mostra a bateria. O PadTide é um projeto independente, sem vínculo com a GameSir.

## Para desenvolvedores

```powershell
./scripts/build.ps1
```

O projeto é em C#/WPF sobre .NET Framework 4.8.

- Regras de versão e de lançamento: [AGENTS.md](AGENTS.md)
- Histórico: [CHANGELOG.md](CHANGELOG.md)
- Problemas conhecidos e soluções: [ERRORS.md](ERRORS.md)

## Licença

[MIT](LICENSE) © luingry
