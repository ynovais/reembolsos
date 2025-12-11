# Reembolso CLI 

## Objetivo
Processador de pedidos de reembolso, via linha de comando, aplicando regras de negócio e prevenção a fraudes usando C# e .NET, com Clean Architecture e foco em SOLID, extensibilidade e testabilidade.

---

## Como Executar

Pré-requisitos: .NET SDK 9.0 ou superior

```
dotnet build
cat pedidos.csv | dotnet run --project Reembolso.CLI
```
> (ou usar redirecionamento de stdin conforme SO)

### Exemplo de entrada (CSV via stdin)
```
Id,TipoProcedimento,DataProcedimento,ValorPago,ClienteId
1,Consulta Médica,2024-02-10,400,123
2,Exame de Imagem,2024-03-01,600,124
3,Exame Laboratorial,2024-04-15,200,125
4,Outros,2024-01-20,150,126
```

### Exemplo de saída (stdout)
```
Id,TipoProcedimento,DataProcedimento,ValorPago,ValorReembolsado,ClienteId,Status
1,Consulta Médica,2024-02-10,400,320,123,Aprovado
...
```

---

## Como Rodar os Testes
```
dotnet test
```

---

## Arquitetura/Camadas (SOLID/Clean)
- **Domain**: Entidades e enums centrais
- **Application**: Regras/serviço de processamento e DTOs de saída
- **Infrastructure**: Leitura/escrita CSV do stdin/stdout
- **CLI**: Ponto de entrada, compõe a solução; orquestra fluxo end-to-end
- **Tests**: xUnit cobrindo regras essenciais e fraudes

## Decisões Técnicas
- Todas as regras de negócio isoladas em `ProcessadorReembolso` (facilita testes e extensão)
- Parser CSV simples, sem dependências externas
- Extensível: novos tipos de procedimento e regras podem ser adicionados por novas branches no processador ou extrações
- Sem banco de dados, persistência ou mensageria

## Regras de Negócio Implementadas:
- Percentuais: Consulta:80%, Imagem:90%, Laboratorial:70%, Outros:50%
- Máximo reembolso procedimento: R$ 500
- Somente pedidos dos últimos 90 dias
- Fraude: Máximo 5 pedidos **ou** R$ 1.500 reembolsados por cliente nos últimos 30 dias; rejeição/suspeita conforme regra

## Possíveis Extensões (extra):
- Suporte a logs de auditoria (pode ser plugado facilmente na Application ou Infra)
- Suporte a volume alto (10.000 linhas): processa em memória em lotes
- Flexibilidade: basta adicionar novo tipo de procedimento ao enum/serviço

## NOTAS
- Nenhuma dependência externa utilizada.
- README cobre arquitetura, execução, testes e como alterar/reutilizar.
- Código 100% testado para regras críticas e casos extremos.
