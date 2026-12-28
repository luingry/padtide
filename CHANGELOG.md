# Changelog

Todas as mudanças relevantes do PadTide ficam registradas aqui, no formato [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e com [versionamento semântico](https://semver.org/lang/pt-BR/).

## [0.5.1] - 2026-12-28

### Corrigido

- Uma atualização só é oferecida e instalada quando o GitHub informa a soma SHA-256 do instalador e o arquivo baixado confere com ela.
- No SwissTechKnife, o PadTide sai na hora ao ser desligado, mesmo que ainda esteja abrindo, e nunca continua aberto depois que o SwissTechKnife fecha.
- O registro de erros não cresce mais sem limite.

## [0.5.0] - 2026-11-06

### Adicionado

- O PadTide agora também funciona como módulo do SwissTechKnife, em um processo próprio. O app instalável continua igual.

## [0.4.0] - 2026-11-06

### Adicionado

- Enquanto carrega, a água do widget e das configurações se move e fica na última leitura de bateria, em vez de encher tudo. Pelo cabo, o controle não informa o nível atual.

## [0.3.0] - 2026-11-06

### Adicionado

- O widget agora enche até o nível da bateria, com o número ajustando o contraste na parte coberta.

## [0.2.0] - 2026-11-06

### Adicionado

- Estado de carregando: com o controle no cabo, um raio aparece no lugar do percentual, no widget e na área de notificação.
- O widget agora fica sempre inteiro dentro do monitor, ao arrastar, ao aumentar o tamanho e ao abrir o programa.

### Alterado

- O contorno do widget ficou um pouco mais grosso.

## [0.1.3] - 2026-11-06

### Alterado

- Os valores de opacidade e tamanho nas configurações ficaram menores, para uma leitura mais equilibrada.

## [0.1.2] - 2026-11-06

### Corrigido

- O ícone continua na área de notificação com o controle desligado, para abrir as configurações ou encerrar o programa a qualquer momento.

## [0.1.1] - 2026-11-06

### Corrigido

- O duplo clique no widget agora abre as configurações.
- Arrastar o widget agora acompanha o mouse com precisão.
- O instalador baixado em uma atualização não fica mais sobrando na pasta temporária.

## [0.1.0] - 2026-11-06

### Adicionado

- Widget flutuante com o contorno de um controle e o percentual de bateria no meio, atualizado a cada 5 segundos.
- Contorno amarelo quando a bateria fica abaixo de 15%.
- Ícone na área de notificação com o percentual.
- O widget e o ícone somem quando o controle é desligado e voltam sozinhos quando ele é ligado.
- Configurações com duplo clique no widget: opacidade, tamanho de 30 a 100 px e início com o Windows.
- Atualização automática pelo GitHub Releases.
