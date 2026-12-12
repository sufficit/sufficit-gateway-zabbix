# Resolução DNS na suíte de contratos Zabbix

Em 11/12/2026, na revisão `1c67d605`, o teste de reutilização do token por contexto encontrou falha de resolução de `example.com` antes de chegar ao provedor simulado. Os 42 testes passaram com uma entrada DNS local para o domínio de exemplo, em ambiente sem rota externa. [Teste de contrato](../test/ZabbixContractTests.cs).

- [ ] Incorporar à preparação da suíte uma resolução de nome previsível para o endereço de exemplo, preservando a validação de destinos do gateway.
- [ ] Em rede isolada e com provedor simulado, repetir os 42 testes e verificar a persistência e a reutilização do token protegido no contexto correto.
