# Texto falado personalizado nos alertas Zabbix (design curto)

## Intenção
O cliente quer que a ligação de alerta fale um texto próprio para cada tipo de problema, montado com os dados do Zabbix dele. A Sufficit não deve gerenciar esses textos: eles ficam no Zabbix do cliente. O agente de IA da tela de configuração do gateway orienta o cliente a escrevê-los.

## Objetivos
- Texto por alarme (trigger) no Zabbix do cliente, via tag `sufficit_speech`, com macros do Zabbix.
- Sem a tag: texto padrão atual, com a severidade falada em português.
- O agente do Blazor sabe que o recurso existe, quais parâmetros chegam e quais macros usar.

## Não-objetivos / anti-objetivos
- Nenhum cadastro, tabela ou tela nova na Sufficit para guardar textos.
- O agente não cria nem altera tags nos triggers do cliente (só orienta).
- Nada sensível em skill ou wiki.

## Abordagens consideradas
- **Texto no Zabbix do cliente via tag de trigger (escolhida):** zero gerência nossa; o texto acompanha o alarme; usa macros nativas.
- Regras de texto no painel Sufficit: descartada, é a gerência que o dono quer evitar.
- Mensagem da ação do Zabbix: descartada, vale para todos os alarmes de uma vez, não por tipo.
- Carregador de skills no Blazor: desnecessário, o catálogo do agente já descobre as habilidades declaradas por página.

## Desenho
1. **Gateway (`sufficit-gateway-zabbix`)**
   - `ZabbixAlertStartRequest.Speech` (opcional). O webhook envia `Speech = {EVENT.TAGS.sufficit_speech}`.
   - `BuildDispatchText`: se `Speech` vier resolvido (não vazio, sem `{...}` literal, não `*UNKNOWN*`), fala só ele; senão, texto padrão com a severidade traduzida (Not classified/Information/Warning/Average/High/Disaster → Não classificado/Informação/Atenção/Média/Alta/Desastre).
   - A automação (`configure_zabbix`) inclui o parâmetro `Speech` no tipo de mídia; clientes já configurados recebem ao reconfigurar.
2. **Skill `sufficit-zabbix-voice-alerts` (`sufficit-ai-skills`)**: parâmetros do webhook, tag `sufficit_speech`, macros comuns, exemplos por tipo de problema, como reconfigurar cliente existente, boas práticas de texto falado.
3. **Wiki (`Sufficit/Gateway/Zabbix/alerts.md`)**: seção genérica "Texto falado personalizado", com link para a skill.
4. **Blazor (tela de configuração do Zabbix)**: habilidade somente leitura `speech_text_guide` via `CreateAIAction`, devolvendo o guia resumido; o prompt da página cita a habilidade.

## Restrições
- Identificadores técnicos em inglês; textos ao usuário em pt-BR.
- Entrega exige deploy do EndPoints (gateway) e do Blazor; skill e wiki seguem os fluxos de publicação próprios.

## Deixado ao implementador
- Limite de tamanho do texto falado (o dispatch já limita o texto persistido).
- Redação exata dos exemplos e do guia.
