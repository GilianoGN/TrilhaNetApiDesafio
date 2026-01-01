# 📋 Trilha .NET - Desafio Gerenciador de Tarefas
Sistema de gerenciamento de tarefas desenvolvido como parte do desafio técnico da trilha .NET. A aplicação permite realizar o CRUD completo de tarefas, incluindo filtragem avançada por título, descrição, status e períodos de data.

## 💻 Sobre o Projeto
O projeto utiliza o padrão de arquitetura __MVC (Model-View-Controller)__ para organizar a lógica de negócio, a interface do usuário e o acesso a dados.

### Principais Funcionalidades:
* __Gestão de Tarefas__: Criação, edição, visualização de detalhes e exclusão de tarefas.
* __Filtros Inteligentes__: Busca refinada na página principal (Index) permitindo filtrar por:
    * Título e Descrição.
    * Status (Pendente/Finalizado).
    * Intervalo de datas (Data Inicial e Final).
* __Interface Responsiva__: Utilização de Bootstrap para garantir que o layout se adapte a diferentes tamanhos de tela.

![TrilhaNetApiDesafio](./img/TelaIndex.png)

## 🛠️ Tecnologias Utilizadas
* __Linguagem__: C#
* __Framework__: ASP.NET Core MVC
* __ORM__: Entity Framework Core (via OrganizadorContext)
* __Banco de Dados__: SQL Server (ou conforme configurado no appsettings.json)
* __Interface__: Razor Pages e Bootstrap

## 📂 Estrutura de Arquivos Principais
* __Models (_Tarefa.cs_, _EnumStatusTarefa.cs_)__: Define a estrutura dos dados, incluindo propriedades como Título, Descrição, Data e o Status via Enum.
* __Controllers (_TarefaController.cs_)__: Contém toda a lógica de controle, gerenciando as requisições HTTP e interagindo com o banco de dados através do contexto.
* __Views__: Arquivos _.cshtml_ que definem a interface visual para cada ação do sistema (Listar, Criar, Editar, Detalhes e Excluir).
* __Context (_OrganizadorContext.cs_)__: Ponte entre o código C# e o Banco de Dados através do Entity Framework.

## ⚙️ Configuração de Banco de Dados
A aplicação está configurada para utilizar o SQL Server através da string de conexão ConexaoPadrao. No arquivo Program.cs, a injeção de dependência configura o contexto para o SQL Server.
### Opções de Conexão por SGBD:
Para alternar entre diferentes bancos de dados, siga as configurações abaixo no seu appsettings.json:
* __SQL Server__: 
    * Driver Recomendado: Microsoft.EntityFrameworkCore.SqlServer
    * String de Conexão: Server=localhost; Database=Agenda; Integrated Security=True;
* __PostgreSQL__:
    * Driver Recomendado: Npgsql.EntityFrameworkCore.PostgreSQL
    * String de Conexão: Host=localhost; Database=Agenda; Username=postgres; Password=senha
* __MySQL__:
    * Driver Recomendado: Pomelo.EntityFrameworkCore.MySql
    * String de Conexão: Server=localhost; Database=Agenda; Uid=root; Pwd=senha;

### Alteração no Program.cs:
Para cada banco, altere a linha de configuração:
* __SQL Server__: options.UseSqlServer(...)
* __PostgreSQL__: options.UseNpgsql(...)
* __MySQL__: options.UseMySql(...)

## 🚀 Como Executar o Projeto
1. Clone o repositório.
2. Certifique-se de ter o SDK do .NET instalado.
3. Configure a string de conexão no arquivo appsettings.json.
4. Execute as migrações para criar o banco de dados:
```Bash
dotnet ef database update
```
5. Inicie a aplicação:
```Bash
dotnet run
```

## 👤 Sobre o Desenvolvedor
### Giliano G. Novais 👋
Profissional com sólida trajetória em gestão e engenharia, migrando para a tecnologia com foco em __Java__ e __C# / .NET__. Minha bagagem anterior me confere competências diferenciadas em:
* __Gestão e Planejamento__: Visão sistêmica e pensamento crítico aplicados ao ciclo de vida de software.
* __Resolução de Problemas__: Experiência técnica em ambientes de alta complexidade (Engenharia Naval).
* __Stack Técnica__: Proficiência em Backend (Spring Boot, .NET), Frontend (Angular) e DevOps (Docker).