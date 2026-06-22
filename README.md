# ATIVIDADE PRÁTICA IV - Cenário 02 - Serviços Técnicos

## Cenário
Empresa de prestação de serviços técnicos (manutenção, instalação, suporte).

## Estrutura

```
ServicosTecnicos/
├── ServicosTecnicos.csproj
├── Program.cs
├── Enums/
│   └── TipoEnums.cs
├── Models/
│   ├── Servico.cs        (abstract)
│   ├── Manutencao.cs
│   ├── Instalacao.cs
│   ├── Suporte.cs
│   ├── Cliente.cs
│   ├── Tecnico.cs
│   └── OrdemServico.cs
└── Services/
    └── Empresa.cs
```

## Conceitos de POO aplicados

- **Abstração**: classe abstrata `Servico`
- **Herança**: `Manutencao`, `Instalacao` e `Suporte` herdam de `Servico`
- **Polimorfismo**: `CalcularValor()` e `ObterFormaExecucao()` sobrescritos
- **Encapsulamento**: atributos privados
- **Composição**: `OrdemServico` possui `Cliente`, `Tecnico` e `Servico`

## Como executar

```bash
dotnet restore
dotnet run
```
