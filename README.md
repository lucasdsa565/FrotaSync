# 🚗 FrotaSync — Sistema de Gerenciamento de Frotas

O **FrotaSync** é um sistema web desenvolvido para auxiliar no gerenciamento e controle de frotas de veículos. A aplicação permite administrar veículos, motoristas, alocações e manutenções, centralizando informações importantes para facilitar o acompanhamento das operações de uma frota.

O projeto foi desenvolvido como parte de um trabalho acadêmico, utilizando **ASP.NET Core Razor Pages**, **C#** e **Entity Framework Core**, aplicando conceitos de programação orientada a objetos, arquitetura em camadas, persistência de dados e regras de negócio.

---

## 📌 Objetivo do Projeto

O objetivo do FrotaSync é oferecer uma solução para organizar as operações de uma frota, permitindo que o gestor acompanhe a disponibilidade dos veículos, controle as alocações realizadas e registre os processos de manutenção.

Além de armazenar informações, o sistema implementa regras de negócio que ajudam a evitar inconsistências, garantindo que determinadas operações só sejam realizadas quando suas condições forem atendidas.

---

## ⚙️ Funcionalidades

### 🚘 Gerenciamento de Veículos
- Cadastro de veículos.
- Consulta dos veículos cadastrados.
- Edição das informações dos veículos.
- Exclusão de registros.
- Controle de quilometragem.
- Acompanhamento do status dos veículos.
- Definição da categoria de CNH exigida para cada veículo.

### 👤 Gerenciamento de Motoristas
- Cadastro de motoristas.
- Consulta dos motoristas cadastrados.
- Edição das informações.
- Exclusão de registros.
- Registro da categoria da Carteira Nacional de Habilitação (CNH).
- Controle da validade da CNH.

### 🔑 Gerenciamento de Alocações
- Associação de veículos a motoristas.
- Registro da data e horário de início da alocação.
- Controle de alocações ativas e concluídas.
- Registro da devolução dos veículos.
- Atualização automática da quilometragem após a devolução.
- Atualização do status do veículo conforme a operação.

### 🔧 Gerenciamento de Manutenções
- Registro de manutenções dos veículos.
- Associação da manutenção ao veículo correspondente.
- Acompanhamento do status da manutenção.
- Registro da conclusão dos serviços.
- Controle dos veículos que estão em manutenção.

### 📊 Relatórios e Consultas
- Visualização das informações da frota.
- Acompanhamento da situação dos veículos.
- Consulta de registros relacionados às operações do sistema.

---

## 🧠 Regras de Negócio

O FrotaSync possui validações para garantir a integridade das operações realizadas no sistema.

### Regras de Alocação
- Um veículo precisa estar disponível para ser alocado.
- Um veículo não pode possuir mais de uma alocação ativa simultaneamente.
- O motorista precisa possuir uma CNH dentro do prazo de validade.
- A categoria da CNH do motorista precisa ser compatível com a categoria exigida pelo veículo.
- Uma alocação só pode ser concluída se estiver ativa.
- A quilometragem informada na devolução não pode ser inferior à quilometragem atual do veículo.

### Atualização de Status
Durante as operações, os status são atualizados para manter as informações consistentes:

- Ao realizar uma alocação, o veículo passa para o status **Em Uso**.
- Ao concluir uma alocação, o veículo retorna para **Disponível**.
- Quando uma manutenção é iniciada, o veículo pode ser identificado como **Em Manutenção**.

Essas regras são aplicadas na camada de serviços, evitando que as páginas da aplicação precisem concentrar toda a lógica do sistema.

---

## 🏗️ Arquitetura do Projeto

O projeto utiliza uma organização em camadas, separando as responsabilidades para facilitar a manutenção, a compreensão e a evolução do código.

| Camada | Responsabilidade |
|---|---|
| **Pages** | Responsável pelas páginas e pela interação com o usuário. |
| **Models** | Contém as entidades que representam os dados do sistema. |
| **InputModels** | Representa os dados recebidos dos formulários, incluindo validações de entrada. |
| **Services** | Centraliza as regras de negócio e coordena as operações do sistema. |
| **Repositories** | Responsável pelo acesso e pelas consultas aos dados persistidos. |
| **Data** | Contém o contexto do Entity Framework Core e a comunicação com o banco de dados. |
| **Configurations** | Define os mapeamentos e as configurações das entidades no banco de dados. |
| **Enums** | Contém valores enumerados utilizados para representar categorias e estados do sistema. |

### Fluxo de Funcionamento

De maneira geral, uma operação segue este fluxo:

1. O usuário realiza uma ação em uma página.
2. A página recebe os dados por meio de um InputModel.
3. O Service executa as validações e regras de negócio.
4. O Repository realiza as consultas ou alterações necessárias.
5. O Entity Framework Core persiste as informações no banco de dados.
6. O resultado retorna à página para ser apresentado ao usuário.

---

## 🛠️ Tecnologias Utilizadas

- **C#** — Linguagem principal de desenvolvimento.
- **ASP.NET Core Razor Pages** — Framework utilizado para construção da aplicação web.
- **.NET 10** — Plataforma de desenvolvimento.
- **Entity Framework Core** — ORM utilizado para comunicação com o banco de dados.
- **SQL Server LocalDB** — Banco de dados utilizado durante o desenvolvimento.
- **ASP.NET Core Identity** — Recursos de autenticação e gerenciamento de usuários.
- **HTML5** — Estrutura das páginas.
- **CSS3** — Estilização da interface.
- **JavaScript** — Recursos de interação no lado do cliente.
- **Git e GitHub** — Controle de versão e hospedagem do código-fonte.

---

## 🗂️ Organização Geral

A estrutura principal do projeto está organizada da seguinte maneira:

```text
FrotaSync/
│
├── Data/
│   ├── Configurations/
│   └── ApplicationDbContext.cs
│
├── Models/
│   ├── Enums/
│   └── InputModels/
│
├── Pages/
│
├── Repositories/
│
├── Services/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
└── FrotaSync.csproj
```

*Observação: a estrutura acima apresenta as principais pastas e arquivos do projeto. Alguns arquivos adicionais podem existir conforme a implementação.*

---

## 🚀 Como Executar o Projeto

### Pré-requisitos

Antes de executar a aplicação, é necessário ter instalado:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Visual Studio](https://visualstudio.microsoft.com/) com suporte ao desenvolvimento ASP.NET e Web.
- SQL Server LocalDB.

### 1. Clonar o Repositório

```bash
git clone https://github.com/SEU-USUARIO/FrotaSync.git
```

Substitua `SEU-USUARIO` pelo seu nome de usuário do GitHub.

### 2. Acessar a Pasta do Projeto

```bash
cd FrotaSync
```

### 3. Configurar o Banco de Dados

Verifique a string de conexão no arquivo `appsettings.json` e configure o acesso ao SQL Server LocalDB.

### 4. Aplicar as Migrações

No terminal, execute:

```bash
dotnet ef database update
```

Caso a ferramenta do Entity Framework Core ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef
```

### 5. Executar a Aplicação

```bash
dotnet run
```

Após a inicialização, acesse o endereço local informado pelo terminal.

---

## 🔐 Autenticação

O sistema utiliza o **ASP.NET Core Identity** para gerenciar a autenticação dos usuários.

Esse recurso permite controlar o acesso à aplicação por meio de contas de usuário, contribuindo para a organização e a segurança das operações.

---

## 🎓 Finalidade Acadêmica

O FrotaSync foi desenvolvido com o propósito de aplicar, na prática, conceitos importantes da Engenharia de Software e do desenvolvimento de aplicações web, incluindo:

- Programação Orientada a Objetos.
- Arquitetura em camadas.
- Separação de responsabilidades.
- Implementação de regras de negócio.
- Padrão Repository.
- Injeção de dependência.
- Operações assíncronas.
- Validação de dados.
- Mapeamento objeto-relacional.
- Persistência de dados.
- Autenticação de usuários.
- Controle de versão com Git.

---

## 📈 Possíveis Evoluções

O sistema pode ser expandido futuramente com recursos como:

- Painéis gerenciais mais completos.
- Indicadores de desempenho da frota.
- Histórico detalhado de utilização dos veículos.
- Controle de custos de manutenção.
- Notificações de vencimento de CNH.
- Alertas de manutenções preventivas.
- Exportação de relatórios em PDF e Excel.

---

## 👨‍💻 Desenvolvimento

Projeto acadêmico desenvolvido como uma aplicação web de gerenciamento de frotas, com foco na organização de dados, aplicação de regras de negócio e utilização de boas práticas de desenvolvimento com .NET.

**FrotaSync — Mais organização e controle para a gestão de frotas.**
