# 📒 ContatosWebAPI

![.NET 10](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server%2022-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)

Uma API RESTful de alta performance desenvolvida com o ecossistema **.NET 10** para o gerenciamento centralizado de contatos. Este projeto utiliza **Scalar** para uma documentação de API mais fluida e moderna, além do Entity Framework Core para persistência robusta de dados.

## 🚀 Stack

O projeto foi construído utilizando as ferramentas mais recentes do mercado:

* **[.NET 10](https://dotnet.microsoft.com/)** - Plataforma de desenvolvimento de última geração.
* **[Entity Framework Core](https://docs.microsoft.com/ef/core/)** - ORM avançado para manipulação de dados.
* **[SQL Server 2022](https://www.microsoft.com/sql-server)** - Banco de dados relacional.
* **[Scalar](https://scalar.com/)** - Interface de documentação e teste de API (substituto moderno ao Swagger).
* **[Visual Studio 2026](https://visualstudio.microsoft.com/insiders/)** - Ambiente de desenvolvimento (IDE).

## ⚙️ Funcionalidades

Fornece endpoints otimizados para operações CRUD:

* `GET /api/contatos` - Listagem completa de contatos.
* `GET /api/contatos/{id}` - Busca detalhada por ID.
* `POST /api/contatos` - Cadastro de novos contatos com validação.
* `PUT /api/contatos/{id}` - Atualização segura de registros.
* `DELETE /api/contatos/{id}` - Remoção de contatos.

## 📂 Estrutura Arquitetural

O projeto segue padrões limpos de organização:

* **📂 Controllers**: Gerenciam as requisições HTTP e definem os endpoints.
* **📂 Models**: Representam as entidades do domínio (`Contato.cs`).
* **📂 Data**: Contexto do EF Core e configurações de acesso a dados.
* **📂 Migrations**: Controle de versão do esquema do banco de dados.

## 🔧 Configuração e Execução

### Pré-requisitos
* SDK do **.NET 10** instalado.
* Instância do **SQL Server 2022** (Local ou Docker).
* **Visual Studio 2026** (com suporte a arquivos `.slnx`).

### Passo a Passo

1.  **Clone o repositório:**
    ```bash
    git clone https://github.com/gabmiranda7/ContatosWebAPI.git
    ```

2.  **Configure o Banco de Dados:**
    Abra o arquivo `appsettings.json` e ajuste a **Connection String** para o seu servidor SQL Server local.

3.  **Execute as Migrations:**
    No Visual Studio, abra o **Package Manager Console** (em *Tools > NuGet Package Manager*) e execute os comandos para criar a migração inicial e atualizar o banco:
    ```powershell
    Add-Migration CriacaoDB
    Update-Database
    ```

4.  **Inicie a Aplicação:**
    Pressione `F5` no Visual Studio ou execute via terminal:
    ```bash
    dotnet run
    ```

5.  **Acesse a Documentação (Scalar):**
    Com a API rodando, acesse a interface interativa do Scalar (geralmente em `/scalar/v1` ou `/scalar` dependendo da sua configuração no `Program.cs`):
    > `https://localhost:PORT/scalar/v1`

## 💡 Exemplos de Uso (JSON)

Para facilitar a integração, aqui está o formato padrão esperado pela API para a criação de um novo contato:

```json
{
  "nome": "Gabriel Miranda",
  "telefone": "11999998888",
  "email": "contato@email.com",
  "categoria": "Eu"
}
```

---

## 👨‍💻 Autor

<div align="center">
  <a href="https://github.com/gabmiranda7">
    <img src="https://github.com/gabmiranda7.png" width="120px" alt="Foto de Gabriel Miranda" />
  </a>
  <br />
  <h3>Gabriel Miranda</h3>
  <br />
  <a href="https://github.com/gabmiranda7" target="_blank"><img src="https://img.shields.io/badge/GitHub-100000?style=for-the-badge&logo=github&logoColor=white" alt="GitHub"/></a><a href="https://instagram.com/gab.miranda7" target="_blank"><img src="https://img.shields.io/badge/Instagram-E4405F?style=for-the-badge&logo=instagram&logoColor=white" alt="Instagram"/></a><a href="https://www.linkedin.com/in/gabmiranda7" target="_blank"><img src="https://img.shields.io/badge/LinkedIn-0077B5?style=for-the-badge&logo=linkedin&logoColor=white" alt="LinkedIn"/></a>
</div>
