# TechNova Service Desk

Sistema corporativo de gestão de chamados e suporte técnico desenvolvido em ASP.NET Core .NET 10.

A plataforma foi projetada para centralizar solicitações internas de TI, controle de atendimentos, acompanhamento de incidentes e geração de relatórios operacionais.

---

# Visão Geral

O TechNova Service Desk permite que colaboradores registrem chamados técnicos, acompanhem o status de atendimento e visualizem métricas operacionais em tempo real através de um painel administrativo moderno.

O sistema foi desenvolvido utilizando arquitetura em camadas, separando domínio, aplicação, API e interface web.

---

# Principais Funcionalidades

- Dashboard administrativo
- Cadastro de chamados
- Controle de status
- Relatórios operacionais
- API REST
- Swagger/OpenAPI
- Persistência em SQLite
- Interface responsiva com Bootstrap 5
- Arquitetura modular
- Estrutura preparada para expansão futura

---

# Tecnologias Utilizadas

| Tecnologia | Finalidade |
|---|---|
| ASP.NET Core .NET 10 | Backend e MVC |
| Entity Framework Core 10 | ORM |
| SQLite | Banco de dados |
| Bootstrap 5 | Interface responsiva |
| Swagger/OpenAPI | Documentação da API |
| C# | Linguagem principal |

![.NET](https://img.shields.io/badge/.NET-10-purple)  ![SQLite](https://img.shields.io/badge/Database-SQLite-green) ![Swagger](https://img.shields.io/badge/API-Swagger-brightgreen)
---

# Estrutura da Solução

```txt
TechNova/
│
├── src/
│   ├── TechNova.API/
│   ├── TechNova.Web/
│   ├── TechNova.Core/
│   └── TechNova.Application/
│
├── tests/
│   └── TechNova.Tests/
│
└── TechNova.sln
```

---

# Arquitetura do Sistema

## TechNova.API

Responsável pela exposição dos endpoints REST do sistema.

Principais responsabilidades:
- gerenciamento de chamados
- comunicação HTTP
- integração com banco de dados
- documentação Swagger
- serialização JSON

---

## TechNova.Web

Responsável pela interface administrativa.

Principais responsabilidades:
- dashboard operacional
- gerenciamento visual de chamados
- relatórios
- navegação do sistema
- experiência do usuário

---

## TechNova.Core

Camada de domínio da aplicação.

Responsável por:
- entidades
- modelos principais
- regras centrais do negócio

---

## TechNova.Application

Camada responsável pelos serviços e regras de aplicação.

Responsável por:
- casos de uso
- serviços
- validações
- lógica de negócio

---

# Funcionalidades Implementadas

## Dashboard Operacional

O sistema possui um dashboard administrativo contendo:

- chamados abertos
- chamados finalizados
- técnicos ativos
- indicadores operacionais
- relatórios resumidos

---

## Gestão de Chamados

O módulo de chamados permite:

- cadastro de solicitações
- controle de status
- listagem de atendimentos
- gerenciamento administrativo

---

## Relatórios

O módulo de relatórios apresenta:

- métricas operacionais
- taxa de resolução
- quantidade de atendimentos
- indicadores simulados de SLA

---

# Banco de Dados

O sistema utiliza SQLite para armazenamento local.

Arquivo gerado automaticamente:

```txt
technova.db
```

---

# Como Executar o Projeto

## Pré-requisitos

- .NET SDK 10
- Visual Studio ou VS Code

---

# Restaurar Dependências

Na raiz da solução:

```bash
dotnet restore
```

---

# Executar API

```bash
cd src/TechNova.API
dotnet run --urls="http://localhost:7001"
```

Swagger:

```txt
http://localhost:7001/swagger
```

---

# Executar Frontend Web

Abra outro terminal:

```bash
cd src/TechNova.Web
dotnet run --urls="http://localhost:5090"
```

Acesse:

```txt
http://localhost:5090
```


---

# Endpoints da API

## Listar Chamados

```http
GET /api/chamados
```

---

## Buscar Chamado por ID

```http
GET /api/chamados/{id}
```

---

## Criar Chamado

```http
POST /api/chamados
```

Exemplo:

```json
{
  "titulo": "Falha no sistema ERP",
  "descricao": "Usuário não consegue acessar o módulo financeiro",
  "status": "Aberto"
}
```

---

# Fluxo do Sistema

```txt
Usuário
   ↓
Frontend MVC
   ↓
Controllers
   ↓
Application Services
   ↓
API REST
   ↓
Entity Framework Core
   ↓
SQLite
```

---

# Objetivo do Projeto

O projeto foi desenvolvido para fins acadêmicos e demonstração prática de:

- arquitetura de software
- desenvolvimento web
- APIs REST
- modelagem UML
- documentação técnica
- padrões de projeto
- organização de soluções .NET

---

# Melhorias Futuras

...

---

# Licença

Projeto acadêmico para fins educacionais.