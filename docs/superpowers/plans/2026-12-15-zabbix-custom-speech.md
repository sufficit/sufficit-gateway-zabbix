# Texto falado personalizado (Zabbix) — Plano de implementação

> Execução nativa nesta sessão (pedido explícito do dono: "implement").

**Goal:** a ligação de alerta fala o texto da tag `sufficit_speech` do trigger do cliente; sem tag, texto padrão com severidade em português; o agente do Blazor orienta o cliente.

**Spec:** `docs/superpowers/specs/2026-12-15-zabbix-custom-speech-design.md`

## Global Constraints
- Identificadores técnicos em inglês (`Speech`, `speech`, `sufficit_speech`, `speech_text_guide`); textos ao usuário em pt-BR.
- Nada guardado do nosso lado; o agente não altera tags do cliente.
- Texto falado limitado a `MaxDispatchTextLength` (1000) como hoje.

## Review Focus
- Tag ausente: Zabbix envia `*UNKNOWN*` → deve cair no texto padrão.
- Macro não expandida (`{EVENT.TAGS.sufficit_speech}` literal) → texto padrão.
- Speech só com espaços/quebras → texto padrão.
- Severidade desconhecida (ex.: "Crítico" vindo traduzido pelo Zabbix do cliente) → falada como veio.
- Speech com quebras de linha → normalizado numa linha, como o restante.

### Task 1: Gateway — `Speech` e severidade em português
**Files:** `src/Contracts/ZabbixAlertStartRequest.cs` (prop `Speech`, JSON `speech`), `src/Services/ZabbixGatewayService.cs` (`BuildDispatchText`, `internal static string? ResolveCustomSpeech(string?)`, `internal static string TranslateSeverity(string?)`), `src/Services/ZabbixAutomationService.cs` (param `Speech = {EVENT.TAGS.sufficit_speech}` + `speech: params.Speech` no script), `test/ZabbixContractTests.cs`.
- [ ] Testes: `DispatchText_SpeaksCustomSpeechVerbatim` (Speech "Nobreak sem energia." → texto == "Nobreak sem energia."); `DispatchText_IgnoresUnresolvedSpeech` (theory: "*UNKNOWN*", "{EVENT.TAGS.sufficit_speech}", "   " → começa com "Alerta Zabbix."); `DispatchText_TranslatesSeverity` (High → "Severidade: Alta."; Disaster → "Desastre"; "Crítico" → "Crítico"); ajustar o teste existente para "Severidade: Alta."; `WebhookScript_SendsSpeech` e parâmetro `Speech` no tipo de mídia (se houver teste de automação, senão asserção sobre `GetWebhookScript()` via internal).
- [ ] Implementar, rodar `dotnet test test/Sufficit.Gateway.Zabbix.Tests.csproj -m:1`, commit.

### Task 2: Skill `sufficit-zabbix-voice-alerts` (sufficit-ai-skills)
**Files:** `skills/sufficit/sufficit-zabbix-voice-alerts/{SKILL.md,LICENSE,release.json}` no padrão de `sufficit-notifications`; índice via `scripts/build_skill_index.py`; `scripts/validate.py`.
- [ ] Conteúdo: parâmetros do webhook, tag `sufficit_speech`, macros comuns, exemplos por tipo de problema, reconfigurar cliente existente, boas práticas de texto falado, limites. Sem dados sensíveis.
- [ ] Validar, commit.

### Task 3: Wiki genérica
**Files:** `sufficit-wiki/Sufficit/Gateway/Zabbix/alerts.md` — seção "Texto falado personalizado", link para a skill.
- [ ] Rodar a checagem do repo (markdown coverage), commit.

### Task 4: Blazor — habilidade `speech_text_guide`
**Files:** `src/Features/Gateway/Zabbix/Pages/ZabbixAssistantSetupPage.razor.cs` (CreateAIAction + handler, somente leitura, sempre habilitada), `ZabbixAssistantSetupPage.AI.razor.cs` (PromptAppend cita a habilidade e a tag).
- [ ] Build do Blazor, commit.

### Task 5: Entrega
- [ ] Push dos repos; deploy do EndPoints (gateway) e do Blazor pelos fluxos oficiais; validar ligação de teste com e sem Speech (duração no CDR).
