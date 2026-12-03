# ConnectApp API

API REST desenvolvida em .NET 8 e C# estruturada em camadas com foco em Domain-Driven Design (DDD), autenticação JWT e acesso a dados via SQL Server, projetada para conectar e centralizar dados do dia a dia de finanças pessoais de forma ágil e genérica.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?style=flat&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-ADO.NET-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT%20Bearer-000000?style=flat&logo=jsonwebtokens&logoColor=white)

## Objetivo

O **ConnectApp** tem como objetivo ser uma aplicação voltada para conectar e organizar informações pessoais do dia a dia relacionadas a **finanças pessoais**, oferecendo uma experiência ágil, prática e genérica para acompanhar:

- **Despesas e gastos:** registro e organização de saídas financeiras cotidianas
- **Receitas:** controle de entradas e fontes de renda
- **Controle financeiro:** acompanhamento contínuo do fluxo financeiro pessoal
- **Investimentos:** consolidação e visão geral de ativos e aplicações pessoais

A proposta é manter uma modelagem flexível para se adaptar à rotina financeira de cada usuário sem burocracia.

## Arquitetura Atual

A solução (`ConnectApp.sln`) já conta com a base backend estruturada em 10 projetos modulares, garantindo baixo acoplamento, separação de responsabilidades e prontidão para a evolução dos módulos financeiros:

### Camadas Principais (Implementadas)

- **`ConnectApp` (API):** Camada de apresentação e entrada HTTP. Contém os controllers REST (`AuthController`, `AccountController`, `UserController`, `BaseController`), extensões de padronização de respostas, pipeline de configuração (`Program.cs`) e templates de ambiente.
- **`ConnectApp.Domains`:** Núcleo do domínio. Define entidades (`Account`, `Auth`, `User`, `Address`, `Email`, `Phone`), parâmetros de entrada, modelos de retorno, mappers e contratos de repositórios e serviços.
- **`ConnectApp.Services`:** Camada de aplicação e regras de negócio. Implementa os fluxos de autenticação e cadastro (`AuthService`, `SignUpService`, `CurrentUser`), gerenciamento de contas e usuários (`AccountService`, `UserService`, `UserValidationService`) e armazenamento de arquivos (`LocalStorageService`).
- **`ConnectApp.Repositories`:** Camada de persistência e segurança. Implementa os repositórios concretos (`AccountRepository`, `AuthRepository`, `UserRepository`, `AddressRepository`, `EmailRepository`, `PhoneRepository`), mapeamento de registros e emissão/validação de tokens (`JwtTokenService`).

### Infraestrutura e Módulos Compartilhados

- **`Data`:** Provedor de conexão com o banco de dados (`IConnectionProvider` e `SqlConnectionProvider`).
- **`SqlDataReaderShared`:** Extensões e funções globais para leitura e conversão tipada de registros a partir de `SqlDataReader`.
- **`Result`:** Biblioteca interna para padronização de retornos (_Result Pattern_ com `Result`, `ResultMessage`, `ResponseMessage` e `Assert`).
- **`Credential`:** Estruturas para encapsulamento de credenciais de acesso.
- **`Functions`:** Utilitários compartilhados para manipulação de datas, strings, números, GUIDs e pares chave-valor.
- **`Helpers`:** Rotinas auxiliares de validação de dados.

## Roadmap Funcional (Evolução)

- [x] Estruturação da solution em camadas (DDD) e bibliotecas compartilhadas
- [x] Autenticação JWT, criptografia de senhas com salt e controle de sessão
- [x] Gestão completa de contas e perfil de usuários (endereços, e-mails e telefones)
- [ ] Módulo de lançamentos financeiros (receitas, despesas e gastos recorrentes)
- [ ] Categorização flexível e metas de controle financeiro pessoal
- [ ] Módulo de acompanhamento de investimentos e consolidação de patrimônio

## Tecnologias

| Tecnologia / Recurso      | Detalhe / Implementação                           |
| :------------------------ | :------------------------------------------------ |
| Framework                 | .NET 8.0 (ASP.NET Core Web API)                   |
| Linguagem                 | C# 12                                             |
| Arquitetura               | Camadas / Domain-Driven Design (DDD)              |
| Banco de Dados            | Microsoft SQL Server                              |
| Acesso a Dados            | ADO.NET (`SqlConnection` / `SqlDataReader`)       |
| Autenticação & Segurança  | JWT (JSON Web Token) e Hashing de Senhas com Salt |
| Documentação de Endpoints | Swagger / OpenAPI + arquivo `.http`               |
| Controle de Versão        | Git / GitHub                                      |

## Como executar

### Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) instalado
- Instância ativa do **Microsoft SQL Server**

### 1. Clonar o repositório

```bash
git clone [https://github.com/JadsonDevWork/connectapp-api.git](https://github.com/JadsonDevWork/connectapp-api.git)
cd connectapp-api
```
