# Exo.WebApi

API RESTful desenvolvida em ASP.NET Core para gerenciamento de projetos e usuários, construída como atividade prática do curso de Desenvolvimento Full-Stack do SENAI.

## Tecnologias Utilizadas

* **C# / .NET 10** (ASP.NET Core Web API)
* **Entity Framework Core** (ORM)
* **SQL Server** (Banco de dados relacional)
* **Swagger / OpenAPI** (Documentação e testes)

## Como Executar o Projeto

1. **Banco de Dados:** Execute o script `cria-db.sql` no SQL Server para criar o banco `ExoApi` e as tabelas `Projetos` e `Usuarios`.
2. **Conexão:** Ajuste a *connection string* no arquivo `Contexts/ExoContext.cs` com as credenciais da sua instância.
3. **Execução:** No terminal, dentro da pasta `Exo.WebApi`, rode:
   ```bash
   dotnet restore
   dotnet run
   ```

## Endpoints Principais

### Projetos (`/api/projetos`)

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/projetos` | Lista todos os projetos cadastrados |
| `GET` | `/api/projetos/{id}` | Busca um projeto específico pelo ID |
| `POST` | `/api/projetos` | Cadastra um novo projeto |
| `PUT` | `/api/projetos/{id}` | Atualiza os dados de um projeto existente |
| `DELETE` | `/api/projetos/{id}` | Remove um projeto pelo ID |

### Usuários (`/api/usuarios`)

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| `GET` | `/api/usuarios` | Lista todos os usuários cadastrados |
| `GET` | `/api/usuarios/{id}` | Busca um usuário específico pelo ID |
| `POST` | `/api/usuarios` | Cadastra um novo usuário |
| `PUT` | `/api/usuarios/{id}` | Atualiza os dados de um usuário existente |
| `DELETE` | `/api/usuarios/{id}` | Remove um usuário pelo ID |
