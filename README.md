# 📚 Sistema de Controle de Leitura

## 🎯 Visão Geral e Objetivo
 
API REST desenvolvida em .NET 10 para permitir que leitoras organizem seus livros, acompanhem o andamento das leituras e monitorem o progresso de suas metas anuais.

Projeto desenvolvido pelo squad Katherine Johnson, como parte do bootcamp de Desenvolvimento .NET.

## Problema 

Leitoras que acompanham vários livros podem ter dificuldade para manter o histórico de leitura, lembrar o progresso e acompanhar se estão avançando em direção às metas anuais.

O sistema busca centralizar essas informações, permitindo o gerenciamento da estante, o acompanhamento das leituras e a organização da vida literária.

## MVP e Fase 2

O desenvolvimento foi dividido em duas fases. O MVP (Fase 1) contempla as funcionalidades essenciais para o controle de leitura. A Fase 2 amplia o sistema com novas funcionalidades definidas a partir das histórias de usuário previstas para a evolução do projeto.

## ✨ Funcionalidades

### Funcionalidades principais — Fase 1

- Cadastro de usuárias e login com autenticação JWT; senhas armazenadas com hash.
- Gerenciamento de livros: cadastro, consulta, edição e exclusão.
- Gerenciamento da estante pessoal, com filtros por status e ano e controle das etapas de leitura.
- Metas anuais de leitura, com acompanhamento da quantidade de livros concluídos, percentual de progresso, livros restantes e média mensal necessária.
- Isolamento dos dados, garantindo que cada usuária acesse apenas suas próprias informações.

### Funcionalidades adicionais — Fase 2

- **Progresso por páginas:** registro por ciclo de leitura, histórico, percentual de conclusão e exclusão do registro mais recente.
- **Lista de desejos:** cadastro de livros com título, autor e categoria, além de listagem com filtro por categoria.
- **Categorias de desejo:** cadastro, consulta, edição e exclusão de categorias.
- **Avaliações:** avaliação de livros lidos com nota de 1 a 5 e comentário opcional, com possibilidade de consulta, edição e exclusão.
- **Detalhes da estante:** consulta com informações sobre o progresso atual e a avaliação do livro, quando houver.

## 💻 Tecnologias Utilizadas
- **Backend:** C#, .NET 10 e ASP.NET Core Web API.
- **Persistência de dados:** Entity Framework Core 10 e PostgreSQL (Npgsql).
- **Autenticação:** JWT (JSON Web Token).
- **Testes:** xUnit e Moq.
- **Documentação da API:** Swagger.
- **Containerização:** Docker.
- **Integração contínua:** GitHub Actions.

## 📁 Estrutura do Projeto

```text
SistemaControleLeitura/
├── Backend/
│   ├── SistemaControleLeitura.Api/
│   ├── SistemaControleLeitura.Application/
│   ├── SistemaControleLeitura.Domain/
│   └── SistemaControleLeitura.Infrastructure/
├── Tests/
│   └── SistemaControleLeitura.Tests/
├── .github/
│   └── workflows/
│       └── ci.yml
├── Dockerfile
├── SistemaControleLeitura.sln
└── README.md
```

O backend está organizado em camadas, separando as responsabilidades da aplicação:

- **Api:** Controllers, configuração e inicialização da API.
- **Application:** Services, DTOs e regras de negócio.
- **Domain:** Entidades, enums e interfaces do domínio.
- **Infrastructure:** Persistência de dados, Entity Framework Core, Repositories e Migrations.
- **Tests:** Testes automatizados da aplicação.
- **Dockerfile:** Instruções para criação da imagem Docker da API.
- **GitHub Actions:** Workflow de integração contínua para automatizar verificações do projeto.

## ⚙️ Como Executar o Backend

### Pré-requisitos

- .NET 10 SDK.
- PostgreSQL instalado e em execução.
- EF Core CLI 10.0.14.

Caso a ferramenta EF Core CLI ainda não esteja instalada, execute:

```bash
dotnet tool install --global dotnet-ef --version 10.0.14
```

### Passo a passo

Na raiz do repositório, restaure e compile o projeto:

```bash
dotnet build
```

Configure o banco de dados e as credenciais JWT utilizando User Secrets. Primeiro, acesse a pasta da API:

```bash
cd Backend/SistemaControleLeitura.Api
```

Configure a conexão com o PostgreSQL:

```bash
dotnet user-secrets set "ConnectionStrings:LeituraDb" "Host=localhost;Port=5432;Database=controle_leitura;Username=postgres;Password=SUA_SENHA"
```

Antes de continuar, certifique-se de que o banco de dados `controle_leitura` já foi criado no PostgreSQL.

Substitua `SUA_SENHA` pela senha configurada no seu PostgreSQL.

Configure as credenciais JWT:

```powershell
$jwtSecret = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:SecretKey" $jwtSecret
dotnet user-secrets set "Jwt:Issuer" "SistemaControleLeitura"
dotnet user-secrets set "Jwt:Audience" "SistemaControleLeitura"
dotnet user-secrets set "Jwt:ExpirationInMinutes" "60"
```

Retorne à raiz do projeto:

```bash
cd ../..
```

Aplique as migrations para criar ou atualizar as tabelas do banco de dados:

```bash
dotnet ef database update -p Backend/SistemaControleLeitura.Infrastructure -s Backend/SistemaControleLeitura.Api
```

Execute a API:

```bash
dotnet run --project Backend/SistemaControleLeitura.Api
```

### Swagger

Com a API em execução, acesse `/swagger` no endereço informado pelo terminal para consultar a documentação e testar os endpoints.

## 🚀 Publicação da API

A API do Sistema de Controle de Leitura está publicada na plataforma Render e utiliza PostgreSQL como banco de dados em produção.

### URLs de acesso

- **API:** https://sistemacontroleleitura.onrender.com
- **Swagger:** https://sistemacontroleleitura.onrender.com/swagger

### Tecnologias de publicação

- .NET 10
- Docker
- PostgreSQL
- Render
- GitHub Actions

### Como testar a API

1. Acesse a documentação pelo endereço público do Swagger.
2. Localize o endpoint `POST /api/autenticacao/login`.
3. Informe as credenciais de uma usuária cadastrada para obter o token JWT.
4. Clique em `Authorize` e informe o token.
5. Utilize os endpoints disponíveis para testar as funcionalidades da aplicação.

## 📌 Regras de Negócio

- O fluxo de leitura segue a ordem **Quero ler → Lendo → Lido**.
- Não é permitido pular etapas do fluxo de leitura.
- Um livro marcado como **Lido** não pode voltar para **Lendo**.
- Para concluir uma leitura, é necessário informar a data de término, que não pode ser anterior à data de início.
- Um livro pode aparecer apenas uma vez na estante de cada usuária.
- Uma releitura cria um novo ciclo de leitura, preservando o histórico anterior.
- A leitura é contabilizada no ano em que foi concluída.
- Cada usuária pode possuir apenas uma meta por ano.
- Livros que estão na estante não podem ser excluídos.
- Cada usuária pode visualizar e gerenciar somente seus próprios dados.
- O e-mail deve ser único e a senha deve possuir no mínimo 8 caracteres.
- O progresso informado deve ser maior que zero e não pode ultrapassar o total de páginas do livro.
- Cada novo registro deve indicar uma página superior à do último progresso registrado.
- O percentual de conclusão é calculado com base na página atual em relação ao total de páginas do livro.
- A usuária pode consultar seu histórico de progresso e excluir somente o registro mais recente.
- Ao excluir o último registro, o progresso atual retorna à página do registro anterior ou a zero, caso não existam registros restantes.
- Se a leitura estiver com status **Lido**, a exclusão do último registro de progresso faz o status retornar para **Lendo**.
- Cada livro da lista de desejos deve pertencer a uma categoria da própria usuária.
- Não é permitido cadastrar títulos repetidos na lista de desejos para a mesma usuária.
- Uma categoria que possua livros associados não pode ser excluída.
- Só é possível avaliar um livro cuja leitura mais recente esteja com status **Lido**.
- A nota é um número inteiro de 1 a 5; o comentário é opcional e tem no máximo 2.000 caracteres.
- Cada item da estante possui no máximo uma avaliação; para alterá-la, utiliza-se a edição.
- A avaliação pode ser editada e excluída mesmo que uma releitura já tenha começado.
- Ao remover um livro da estante, sua avaliação também é removida.

## 📌 Endpoints da API

A API disponibiliza **29 ações HTTP**, organizadas por funcionalidade. Todos os endpoints exigem autenticação via JWT, exceto o cadastro de usuárias e o login.

### Usuários e autenticação

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/usuarios` | Cadastra uma usuária. |
| `POST` | `/api/autenticacao/login` | Realiza o login e retorna o token JWT. |

### Livros

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/livros` | Cadastra um livro. |
| `GET` | `/api/livros` | Lista os livros da usuária autenticada. |
| `GET` | `/api/livros/{id}` | Consulta um livro pelo ID. |
| `PUT` | `/api/livros/{id}` | Atualiza os dados de um livro. |
| `DELETE` | `/api/livros/{id}` | Exclui um livro, desde que não esteja na estante. |

### Estante

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/estante` | Adiciona um livro à estante. |
| `GET` | `/api/estante` | Lista os itens da estante, com filtros opcionais por status e ano. |
| `GET` | `/api/estante/{id}/detalhes` | Consulta os detalhes de um item, incluindo progresso atual e avaliação, quando houver. |
| `PATCH` | `/api/leituras/{id}/status` | Altera o status de uma leitura. |
| `POST` | `/api/estante/{id}/leituras` | Inicia um novo ciclo de leitura ou releitura. |
| `DELETE` | `/api/estante/{id}` | Remove um item da estante. |

### Metas anuais

| Método | Endpoint | Descrição |
|---|---|---|
| `PUT` | `/api/metas/{ano}` | Define ou atualiza a meta de leitura de um ano. |
| `GET` | `/api/metas/{ano}/progresso` | Consulta o progresso da meta anual. |

### Progresso da leitura

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/leituras/{idLeitura}/progresso` | Registra uma nova página alcançada na leitura. |
| `GET` | `/api/leituras/{idLeitura}/progresso` | Consulta o histórico de progresso da leitura. |
| `DELETE` | `/api/leituras/{idLeitura}/progresso/ultimo` | Exclui o registro mais recente de progresso. |

### Categorias da lista de desejos

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/categorias-desejo` | Cadastra uma categoria. |
| `GET` | `/api/categorias-desejo` | Lista as categorias da usuária. |
| `PUT` | `/api/categorias-desejo/{id}` | Atualiza uma categoria. |
| `DELETE` | `/api/categorias-desejo/{id}` | Exclui uma categoria, desde que não possua desejos associados. |

### Lista de desejos

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/desejos` | Adiciona um livro à lista de desejos. |
| `GET` | `/api/desejos` | Lista os livros da lista de desejos, com filtro opcional por categoria. |
| `DELETE` | `/api/desejos/{id}` | Remove um livro da lista de desejos. |

### Avaliações

O parâmetro `itemEstanteId` identifica o item da estante, e não o livro ou o ciclo de leitura.

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/avaliacoes` | Cadastra uma avaliação. |
| `GET` | `/api/avaliacoes/{itemEstanteId}` | Consulta a avaliação de um item da estante. |
| `PUT` | `/api/avaliacoes/{itemEstanteId}` | Atualiza uma avaliação. |
| `DELETE` | `/api/avaliacoes/{itemEstanteId}` | Exclui uma avaliação. |

Os parâmetros opcionais de filtro são enviados pela query string. Por exemplo:

- `/api/estante?status=Lido&ano=2026`
- `/api/desejos?categoriaId=2`

A documentação interativa, incluindo os parâmetros e formatos de requisição e resposta, está disponível pelo Swagger durante a execução da API.

## 🧪 Testes Automatizados

O projeto possui testes automatizados utilizando **xUnit** e **Moq**, contemplando o domínio, serviços, repositórios e controllers, com foco na validação das regras de negócio e no comportamento da aplicação.

Para executar os testes, utilize o comando abaixo na raiz do repositório:

```bash
dotnet test
```

## 🧩 Modelo de Dados, Decisões de Modelagem e DER

O banco de dados é composto por nove entidades principais:

- **Usuario:** armazena os dados da usuária cadastrada.
- **Livro:** armazena os dados dos livros cadastrados por cada usuária.
- **ItemEstante:** representa a inclusão de um livro na estante.
- **Leitura:** representa cada ciclo de leitura de um livro, incluindo status, datas e progresso atual.
- **RegistroProgresso:** armazena o histórico de páginas alcançadas em cada ciclo de leitura.
- **MetaAnual:** registra a meta de leitura definida por uma usuária para determinado ano.
- **CategoriaDesejo:** representa as categorias criadas pela usuária para organizar sua lista de desejos.
- **DesejoLeitura:** armazena os livros adicionados à lista de desejos.
- **Avaliacao:** armazena a nota e o comentário atribuídos a um livro da estante.

### Principais decisões de modelagem

- A separação entre `ItemEstante` e `Leitura` permite que um livro apareça uma única vez na estante e possua vários ciclos de leitura, preservando o histórico de releituras.
- O status pertence à entidade `Leitura`, e o status atual do livro é determinado pelo ciclo de leitura mais recente.
- A entidade `Leitura` armazena o progresso atual por meio da propriedade `ProgressoAtual`, enquanto `RegistroProgresso` preserva o histórico de páginas registradas.
- A avaliação está relacionada a `ItemEstante`, e não a `Leitura`. Dessa forma, representa a opinião sobre o livro, independentemente da quantidade de vezes que ele foi lido.
- Cada item da estante pode possuir, no máximo, uma avaliação.
- A lista de desejos é independente do cadastro de livros da biblioteca pessoal, permitindo registrar livros que a usuária ainda não possui.
- As categorias e os livros desejados estão vinculados à usuária responsável por seus registros.
- Restrições de unicidade impedem que o mesmo livro seja adicionado mais de uma vez à estante e que uma usuária possua mais de uma meta para o mesmo ano. A entidade `MetaAnual` possui uma restrição de unicidade composta pelos campos `UsuarioId` e `Ano`.

### Diagrama Entidade-Relacionamento (DER)

O diagrama apresenta as nove entidades persistidas e seus principais relacionamentos.

```mermaid
erDiagram
    USUARIO ||--o{ LIVRO : possui
    USUARIO ||--o{ META_ANUAL : define
    USUARIO ||--o{ CATEGORIA_DESEJO : cria
    USUARIO ||--o{ DESEJO_LEITURA : registra
    LIVRO ||--o| ITEM_ESTANTE : aparece_em
    ITEM_ESTANTE ||--o{ LEITURA : contem_ciclos
    LEITURA ||--o{ REGISTRO_PROGRESSO : registra
    ITEM_ESTANTE ||--o| AVALIACAO : recebe
    CATEGORIA_DESEJO ||--o{ DESEJO_LEITURA : agrupa

    USUARIO {
        int IdUsuario PK
        string Nome
        string Email UK
        string SenhaHash
    }
    LIVRO {
        int Id PK
        int UsuarioId FK
        string Titulo
        string Autor
        int NumeroPaginas
    }
    ITEM_ESTANTE {
        int Id PK
        int LivroId FK, UK
        datetime DataAdicao
    }
    LEITURA {
        int Id PK
        int ItemEstanteId FK
        int ProgressoAtual
        string Status
        datetime DataInicio "opcional"
        datetime DataTermino "opcional"
    }
    REGISTRO_PROGRESSO {
        int Id PK
        int LeituraId FK
        int Pagina
        datetime DataRegistro
    }
    META_ANUAL {
        int Id PK
        int UsuarioId FK
        int Ano UK
        int QuantidadeMeta
    }
    CATEGORIA_DESEJO {
        int Id PK
        int UsuarioId FK
        string Nome
    }
    DESEJO_LEITURA {
        int Id PK
        int UsuarioId FK
        int CategoriaId FK
        string Titulo
        string Autor
        datetime DataAdicao
    }
    AVALIACAO {
        int Id PK
        int ItemEstanteId FK, UK
        int Nota
        string Comentario "opcional"
        datetime DataAvaliacao
    }
```

## 👩‍💻 Integrantes e Contribuições

- **Bianca Fernandes:** Cadastro, autenticação JWT e integração da base da API.
- **Mariana Brombilla:** Configuração do projeto e do banco de dados e gerenciamento de livros.
- **Yasmin Bezerra:** Gerenciamento da estante e status de leitura.
- **Rosana Lima:** Metas anuais e acompanhamento do progresso.

 
