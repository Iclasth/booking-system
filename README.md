# BookingSystem API - Sistema de Agendamentos

> 🇺🇸 *Looking for the English version? [Click here](./README.en.md).*

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft%20sql%20server&logoColor=white)

## 📌 Sobre o Projeto

O **BookingSystem API** é um sistema de back-end robusto projetado para digitalizar e otimizar a gestão de horários de negócios locais. O objetivo central é fornecer uma infraestrutura escalável que permita que barbearias, clínicas e outros prestadores de serviços abandonem a agenda de papel e modernizem o atendimento aos seus clientes.

Este projeto serve como um template arquitetural de alto nível e um portfólio prático, demonstrando a aplicação de conceitos fundamentais e sólidos no ecossistema .NET.

## 🏗️ Arquitetura e Tecnologias

O projeto foi estruturado utilizando princípios de **Clean Architecture** (Arquitetura em Camadas), garantindo a separação de responsabilidades, manutenibilidade e facilidade para testes futuros.

- **Framework:** .NET 8 / C#
- **Banco de Dados:** SQL Server
- **ORM:** Entity Framework Core
- **Segurança e Autenticação:** ASP.NET Core Identity & JWT (JSON Web Tokens)
- **Documentação:** Swagger / OpenAPI

## 🚀 Funcionalidades

- [x] Configuração da infraestrutura de banco de dados e gerenciamento de identidades.
- [ ] Cadastro e gestão de Profissionais (Providers) e Serviços (Services).
- [ ] Motor de agendamentos com validação de conflitos de horário.
- [ ] Autenticação e autorização baseada em Roles (Cliente, Profissional, Admin).

## 📄 Documentação da API

A API é totalmente documentada via Swagger, permitindo a visualização e teste interativo de todos os endpoints.

<!-- *(Adicionar aqui uma imagem/screenshot da interface do Swagger rodando no navegador)*
`![Swagger UI](./docs/swagger-screenshot.png)` -->

## 🛠️ Como Executar Localmente

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server em execução (LocalDB ou instância completa)

### Passos
1. Clone o repositório:
   ```bash
   git clone [https://github.com/SeuUsuario/BookingSystemAPI.git](https://github.com/SeuUsuario/BookingSystemAPI.git)
2. Navegue até a pasta do projeto:

    ```Bash
    cd BookingSystemAPI/BookingSystem.API
    Verifique a string de conexão no arquivo appsettings.json:

    JSON
    "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;     Database=BookingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
    }
3. Aplique as migrations para gerar o banco de dados:

    ```Bash
    dotnet ef database update
4. Execute a aplicação:

    ```Bash
    dotnet run

## 🗺️ Roadmap e Próximos Passos
- Implementação de tratamento global de exceções.

- Cobertura de testes automatizados (xUnit + Moq).

- Desenvolvimento de uma interface de usuário (UI) simples utilizando Angular.

- Futura integração com serviços de mensageria (ex: Bot do WhatsApp para notificações de agendamento).

## 👨‍💻 Autor
Iclei Arthur\
Desenvolvedor Back-End Júnior especializado em C# / .NET.

- LinkedIn

- 99Freelas