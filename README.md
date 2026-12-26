# Estudos em C# — Referência Prática

Repositório com 15 projetos pequenos de console em C# voltados à revisão de recursos da linguagem (construtores, tipos, POO, interfaces, coleções e iteradores). Os códigos foram refatorados para nomenclatura mais limpa e testados no Visual Studio, mantendo o foco didático de cada exemplo.

## Estrutura

- `01-tipos-construtores-e-membros/`
  - `09-primary-constructor-e-this`
  - `11-propriedades-get-set-e-init`
  - `14-ref-e-tuplas`
  - `15-struct-vs-class`
  - `18-const-e-readonly`
  - `19-required-init-e-expression-body`
  - `23-construtor-estatico`
- `02-poo-e-interfaces/`
  - `33-polimorfismo-override-vs-new`
  - `35-abstract-override-e-sealed`
  - `40-interface-implementacao-explicita`
- `03-colecoes-iteradores-e-sintaxe/`
  - `41-indices-ranges-e-null-conditional`
  - `42-iteradores-yield-return-e-break`
  - `44-sobrecarga-de-indexadores`
  - `45-list-capacidades`
  - `46-dictionary-e-trygetvalue`

## Observações

- Alguns exemplos contêm trechos comentados de propósito (por exemplo, reatribuições inválidas para ilustrar `const`, `readonly` ou `init`).
- Cada pasta contém seu próprio projeto/solução de console para execução isolada.

## Como executar

1. Abra a solução ou o projeto desejado no Visual Studio (ou use `dotnet run` dentro da pasta do projeto).