# 📚 Sistema de Controle de Leitura

## 🎯 Visão Geral e Objetivo
 
API REST desenvolvida em .NET 10 para permitir que leitoras organizem seus livros, acompanhem o andamento das leituras e monitorem o progresso de suas metas anuais.

O sistema permite cadastrar uma conta, registrar livros, adicioná-los à estante, atualizar o status de leitura e acompanhar a quantidade de livros concluídos em cada ano.

Projeto desenvolvido pelo squad Katherine Johnson, como parte do bootcamp de Desenvolvimento .NET.

## 💻 Tecnologias Utilizadas
- **Backend:** C#, .NET 10 e ASP.NET Core Web API.
- **Persistência de dados:** Entity Framework Core 10 e SQLite.
- **Autenticação:** JWT (JSON Web Token).
- **Testes:** xUnit e Moq.
- **Documentação da API:** Swagger.

## 📁 Estrutura do Projeto

```text
SistemaControleLeitura/
├── Backend/
│   ├── SistemaControleLeitura.Api/
│   ├── SistemaControleLeitura.Application/
│   ├── SistemaControleLeitura.Domain/
│   └── SistemaControleLeitura.Infrastructure/
└── Tests/
    └── SistemaControleLeitura.Tests/
```

O backend está organizado em camadas, separando as responsabilidades da aplicação:

- **Api:** Controllers, configuração e inicialização da API.
- **Application:** Services e regras de negócio.
- **Domain:** Entidades e enums do domínio.
- **Infrastructure:** Persistência de dados, Entity Framework Core, Repositories e Migrations.
- **Tests:** Testes automatizados da aplicação.

## ⚙️ Como Executar o Backend

### Pré-requisitos

- .NET 10 SDK.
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

Configure as credenciais JWT utilizando User Secrets. Primeiro, acesse a pasta da API:

```bash
cd Backend/SistemaControleLeitura.Api
```

Gere uma chave secreta aleatória e configure as demais informações:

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

Aplique as migrations para criar ou atualizar o banco de dados:

```bash
dotnet ef database update -p Backend/SistemaControleLeitura.Infrastructure -s Backend/SistemaControleLeitura.Api
```

Execute a API:

```bash
dotnet run --project Backend/SistemaControleLeitura.Api
```

### Swagger

Com a API em execução, acesse `/swagger` no endereço informado pelo terminal para consultar a documentação e testar os endpoints.

## ✨ Funcionalidades Implementadas

### Cadastro e autenticação de usuárias

- Cadastro de usuárias com validação dos dados.
- Validação de e-mail único.
- Armazenamento de senha com hash.
- Login com autenticação JWT.
- Proteção dos endpoints por autenticação.
- Isolamento dos dados por usuária autenticada.

### Gerenciamento de livros

- Cadastro de livros.
- Listagem dos livros cadastrados.
- Consulta de livro por ID.
- Atualização dos dados de um livro.
- Exclusão de livros, respeitando as regras de negócio.

### Gerenciamento da estante

- Adição de livros à estante.
- Listagem dos livros da estante.
- Filtro por status de leitura.
- Alteração do status de leitura.
- Validação das regras de transição de status.
- Início de releitura de livros concluídos.
- Remoção de livros da estante.

### Metas anuais

- Definição de meta anual de leitura.
- Acompanhamento da quantidade de livros concluídos.
- Cálculo do percentual de progresso.
- Cálculo da média mensal necessária para atingir a meta.

### Progresso por páginas

- Registro do progresso da leitura por página.
- Validação do número de páginas informado em relação ao total do livro.
- Consulta ao histórico de progresso.
- Cálculo do percentual de conclusão da leitura.
- Exclusão do último registro de progresso, permitindo corrigir lançamentos.
- Restauração do progresso anterior após a exclusão.
- Retorno do status de Lido para Lendo quando o último registro é excluído.

### Avaliações

- Cadastro de avaliação (nota de 1 a 5 estrelas, no estilo Goodreads, e resenha opcional) para livros com status Lido.
- Consulta, edição e exclusão da avaliação de um livro da estante.
- A resposta inclui a nota também em estrelas (ex.: `★★★★☆`).
- Exibição da avaliação na consulta detalhada do item da estante.

## 📌 Regras de Negócio

- O fluxo de leitura segue a ordem **Quero ler → Lendo → Lido**.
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
- A pessoa pode consultar seu histórico de progresso e excluir somente o registro mais recente.
- Ao excluir o último registro, o progresso atual retorna à página do registro anterior ou a zero, caso não existam registros restantes.
- Se a leitura estiver com status Lido, a exclusão do último registro de progresso faz o status retornar para Lendo.
- Só é possível avaliar um livro cuja leitura mais recente esteja com status Lido.
- A nota é um número inteiro de 1 a 5; o comentário é opcional e tem no máximo 2000 caracteres.
- Cada item da estante possui no máximo uma avaliação; para alterá-la, usa-se a edição.
- A avaliação pode ser editada e excluída mesmo que uma releitura já tenha começado.
- Ao remover um livro da estante, a avaliação dele também é removida.

## 📌 Endpoints da API

Os endpoints abaixo estão documentados no Swagger. As rotas protegidas exigem autenticação via JWT.

### Usuário

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/usuarios` | Cadastra uma usuária. |
| `POST` | `/api/autenticacao/login` | Realiza o login e retorna o token JWT. |

### Livros

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/livros` | Cadastra um livro. |
| `GET` | `/api/livros` | Lista os livros da usuária autenticada. |
| `GET` | `/api/livros/{id}` | Consulta um livro por ID. |
| `PUT` | `/api/livros/{id}` | Atualiza os dados de um livro. |
| `DELETE` | `/api/livros/{id}` | Exclui um livro. |

### Estante

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/estante` | Adiciona um livro à estante. |
| `GET` | `/api/estante` | Lista os livros da estante. |
| `PATCH` | `/api/leituras/{id}/status` | Altera o status de uma leitura. |
| `POST` | `/api/estante/{id}/leituras` | Inicia uma nova leitura (releitura). |
| `DELETE` | `/api/estante/{id}` | Remove um livro da estante. |

### Metas

| Método | Endpoint | Descrição |
|---|---|---|
| `PUT` | `/api/metas/{ano}` | Define ou atualiza a meta de leitura de um ano. |
| `GET` | `/api/metas/{ano}/progresso` | Consulta o progresso da meta anual. |

### Progresso da leitura

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/leituras/{id}/progresso` | Registra uma nova página alcançada na leitura. |
| `GET` | `/api/leituras/{id}/progresso` | Consulta o histórico de progresso da leitura. |
| `DELETE` | `/api/leituras/{id}/progresso/ultimo` | Exclui o registro mais recente de progresso. |

### Categorias de Desejo

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/categorias-desejo` | Cadastra uma nova categoria de desejo. |
| `GET` | `/api/categorias-desejo` | Lista as categorias da usuária autenticada. |
| `PUT` | `/api/categorias-desejo/{id}` | Atualiza uma categoria existente. |
| `DELETE` | `/api/categorias-desejo/{id}` | Exclui uma categoria, desde que não possua desejos associados. |

### Lista de Desejos

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/desejos` | Adiciona um livro à lista de desejos. |
| `GET` | `/api/desejos` | Lista os livros da lista de desejos. |
| `GET` | `/api/desejos?categoriaId={id}` | Filtra os livros da lista de desejos por categoria. |
| `DELETE` | `/api/desejos/{id}` | Remove um livro da lista de desejos. |

### Avaliações

O identificador usado nas rotas é o `itemEstanteId` (o item do livro na estante).

| Método | Endpoint | Descrição |
|---|---|---|
| `POST` | `/api/avaliacoes` | Avalia um livro lido (`itemEstanteId`, `nota`, `comentario`). |
| `GET` | `/api/avaliacoes/{itemEstanteId}` | Consulta a avaliação de um livro. |
| `PUT` | `/api/avaliacoes/{itemEstanteId}` | Edita a nota e o comentário. |
| `DELETE` | `/api/avaliacoes/{itemEstanteId}` | Exclui a avaliação. |

A documentação interativa, incluindo parâmetros e formatos de requisição e resposta, está disponível pelo Swagger durante a execução da API.


## 🧪 Testes Automatizados

O projeto possui testes automatizados utilizando **xUnit** e **Moq**, contemplando serviços e regras de negócio da aplicação.

Para executar os testes, utilize na raiz do repositório:

```bash
dotnet test
```

## 🧩 Modelo de Dados e Decisões de Modelagem

O domínio é composto pelas entidades principais:

- **Usuario:** representa a usuária cadastrada.
- **Livro:** armazena os dados dos livros cadastrados.
- **ItemEstante:** representa a presença de um livro na estante.
- **Leitura:** representa cada ciclo de leitura de um livro.
- **MetaAnual:** armazena a meta definida para determinado ano.
- **RegistroProgresso:** armazena o histórico de páginas alcançadas em cada leitura.
- **Avaliacao:** armazena a nota e o comentário de um livro lido, com relação 1:1 com `ItemEstante`.

A separação entre `ItemEstante` e `Leitura` permite que um livro permaneça uma única vez na estante e tenha vários ciclos de leitura ao longo do tempo.

O status é armazenado na entidade `Leitura`, evitando duplicidade de informações. O status atual é determinado pela leitura mais recente.

A entidade `Leitura` também armazena o progresso atual em páginas por meio da propriedade `ProgressoAtual`. Os registros da entidade `RegistroProgresso` preservam o histórico de evolução da leitura.

A avaliação pertence ao `ItemEstante` (e não à `Leitura`): ela representa a opinião da pessoa sobre o livro, e não sobre um ciclo específico, então uma releitura não cria outra avaliação.

## 👩‍💻 Integrantes e Contribuições

- **Bianca Fernandes:** Cadastro, autenticação JWT e integração da base da API.
- **Mariana Brombilla:** Configuração do projeto e do banco de dados e gerenciamento de livros.
- **Yasmin Bezerra:** Gerenciamento da estante e status de leitura.
- **Rosana Lima:** Metas anuais e acompanhamento do progresso.

 
