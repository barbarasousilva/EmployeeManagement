# Employee Management System

Sistema corporativo de gestão de colaboradores, desenvolvido com foco em escalabilidade, segurança e experiência do usuário. A solução integra uma API RESTful robusta em .NET 8 com uma interface moderna em React, totalmente containerizados via Docker.

## Tecnologias e Arquitetura

O projeto foi construído seguindo os princípios da **Clean Architecture** e **DDD (Domain-Driven Design)**, garantindo baixo acoplamento, alta coesão e facilidade de manutenção.

- **Backend:** .NET 8 (C#)
- **Frontend:** React (Vite, TypeScript, Material UI)
- **Banco de Dados:** PostgreSQL
- **Containerização:** Docker & Docker Compose
- **Testes:** xUnit, Moq, FluentAssertions
- **Logs:** Serilog

### Decisões Arquiteturais e Padrões

* **SOLID & Injeção de Dependência:** Todo o sistema utiliza injeção de dependência nativa do .NET para inverter o controle e facilitar testes.
* **Logging Desacoplado:** Foi configurado o **Serilog** no `Program.cs` para estruturação de logs (Console/File), mas a aplicação depende estritamente da abstração `ILogger`. Isso evita acoplamento forte com a biblioteca de log, permitindo trocá-la futuramente sem alterar as regras de negócio.
* **Authentication:** Implementada via **JWT (JSON Web Token)** para garantir segurança stateless nas requisições.
* **Database Initialization:** O container do banco utiliza scripts automatizados (`init.sql`) para garantir a integridade do schema na inicialização.
* **Data Seeding Pattern:** A aplicação possui um serviço de *Seed* resiliente que verifica o estado do banco e provisiona o usuário administrativo inicial automaticamente.

## Como Executar o Projeto

A solução foi desenhada para ser "One-Click Run" utilizando Docker.

### Pré-requisitos
* Docker e Docker Compose instalados.
* Git instalado.

### Passo a Passo

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/barbarasousilva/EmployeeManagement.git
    cd EmployeeManagement
    ```

2.  **Suba os containers:**
    Execute o comando abaixo na raiz do projeto:
    ```bash
    docker compose up -d --build
    ```
    *Aguarde alguns instantes para que o restore do .NET, o build do React e a inicialização do Banco de Dados sejam concluídos.*

3.  **Acesse a Aplicação:**

    * **Frontend (Aplicação Web):** [http://localhost:5173](http://localhost:5173)
    * **Swagger (Documentação API):** [http://localhost:8080/swagger/index.html](http://localhost:8080/swagger/index.html)

---
### Acesso Inicial (Seed Data)

Assim que a API inicia pela primeira vez, o **Seed Service** cria automaticamente um usuário com perfil de Diretor para que você possa realizar o primeiro login:

* **Email:** `admin@empresa.com`
* **Senha:** `SenhaForte@123`

---
## Acesso ao Banco de Dados (PostgreSQL)

O banco de dados roda isolado em um container, expondo a porta `5432` para conexão via ferramentas externas (DBeaver, PgAdmin, Datagrip) ou comunicação interna.

**Credenciais de Conexão:**
* **Host:** `localhost`
* **Porta:** `5432`
* **Database:** `EmployeeDb`
* **Usuário:** `admin_employee`
* **Senha:** `S3nh4_Forte_Postgres_2026!`

**Conexão via Docker CLI:**
```bash
docker exec -it employee_postgres psql -U admin_employee -d EmployeeDb
```

---
## Estratégia de Testes

O projeto conta com uma suíte de testes unitários focada na garantia das regras de negócio críticas.

* **Unit Tests (Domain & UseCases):** Cobrem validações de entidades, regras de hierarquia (ex: Gerente não pode criar Diretor), validação de maioridade e unicidade de documentos.
* **Comando para rodar os testes:**
    ```bash
    dotnet test
    ```

> **Nota sobre Testes de Integração:**
> Para este escopo, priorizou-se a cobertura unitária da camada de Domínio e Aplicação (Core). A implementação de **Testes de Integração** (validando o fluxo completo HTTP -> Controller -> DB) é identificada como um ponto de melhoria futura (Tech Debt consciente) para garantir a integridade dos contratos da API em cenários de borda.

---

## Notas de Segurança (Configuração Docker)

Para fins de facilidade de execução, as variáveis de ambiente (como Connection Strings e Chaves JWT) foram definidas diretamente no `docker-compose.yml`.

**Em Produção:**
* Dados sensíveis jamais devem ser commitados no repositório.
* Deve-se utilizar arquivos `.env` (adicionados ao `.gitignore`) ou serviços de Secret Management (ex: Azure Key Vault, AWS Secrets Manager) para injetar essas credenciais em tempo de execução.

---
## Logs e Monitoramento

O sistema utiliza **Serilog** para registro estruturado de eventos, erros e auditoria de segurança. Além da visualização em tempo real via console do Docker, os logs são persistidos fisicamente em disco.

**Localização dos Arquivos:**
Os arquivos de log são gerados automaticamente na pasta `logs/` localizada na raiz do projeto.

**Detalhes da Configuração:**
* **Rotação:** Diária (um arquivo novo por dia).
* **Níveis de Log:**
    * `Information`: Fluxo normal de operação e tentativas de login/criação bem-sucedidas.
    * `Warning`: Tentativas de violação de hierarquia ou regras de negócio (ex: Gerente tentando criar Diretor).
    * `Error`: Exceções não tratadas e falhas críticas.
* **Persistência:** O volume do Docker garante que os logs não sejam perdidos mesmo se o container for reiniciado.

---

## Funcionalidades Principais

* [x] CRUD Completo.
* [x] Validação de CPF único e Maioridade (18+).
* [x] Gestão de Telefones Múltiplos.
* [x] Hierarquia de Permissões (Diretor > Gerente > Colaborador).
* [x] Vinculação de Gestores.
* [x] Autenticação e Autorização via Token.