# Controle de Despesas Pessoais

Aplicativo acadêmico desenvolvido para a disciplina de Desenvolvimento Mobile do curso de Ciência da Computação da URI Erechim. O sistema permite organizar receitas e despesas, acompanhar a situação dos pagamentos e consultar o saldo financeiro de forma prática. Os dados são armazenados localmente, sem necessidade de um servidor externo.

## Identificação

| Informação | Descrição |
| --- | --- |
| Acadêmico | Ruan Ferreira Casarotto |
| Matrícula | 108366 |
| Turma | 2024T1 |
| Professor | Daniel Menin Tortelli |
| Disciplina | Desenvolvimento Mobile |

## Funcionalidades

- Tela inicial com atalhos e menu lateral de navegação.
- Cadastro, consulta, edição e exclusão de categorias e formas de pagamento.
- Cadastro de receitas e despesas com descrição, valor, data, categoria, forma de pagamento e situação.
- Pesquisa em tempo real por descrição e filtros combinados por tipo, período e situação.
- Alteração rápida da situação de um lançamento entre efetivado e pendente.
- Resumo financeiro com receitas recebidas, despesas pagas, despesas pendentes, saldo atual e saldo previsto.
- Consulta de despesas agrupadas por categoria.
- Validação dos formulários e confirmação antes da exclusão de registros.
- Dados de demonstração fictícios cadastrados automaticamente em uma instalação nova com banco vazio.

## Tecnologias

- C# e .NET 10
- .NET MAUI e XAML
- SQLite com `sqlite-net-pcl`
- Arquitetura MVVM e camada DAO
- Visual Studio

A interface utiliza Label, Entry, Button, CheckBox, RadioButton, Image, ListView e Grid. A navegação utiliza FlyoutPage, NavigationPage, TabbedPage e páginas modais. No Android, mensagens rápidas são implementadas com Toast.

## Estrutura do projeto

```text
ControleDespesas/
├── ControleDespesas.slnx
├── ControleDespesas/
│   ├── Models/
│   ├── DAO/
│   ├── ViewModels/
│   ├── Views/
│   ├── Platforms/
│   ├── Properties/
│   ├── Resources/
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MauiProgram.cs
│   └── ControleDespesas.csproj
├── Documentacao/
│   ├── Relatorio_Final_ControleDespesas.pdf
│   └── DER.pdf
├── .gitignore
└── README.md
```

- **Models:** entidades Categoria, FormaPagamento e Lancamento.
- **DAO:** criação das tabelas, inicialização dos dados e operações de persistência.
- **ViewModels:** carregamento das listas, filtros e cálculos do resumo financeiro.
- **Views:** interfaces, formulários, eventos e navegação.
- **Platforms:** arquivos específicos de Android e Windows.

## Banco de dados

O arquivo `despesas.db3` é criado automaticamente no diretório de dados do aplicativo. O banco possui três tabelas:

| Tabela | Finalidade |
| --- | --- |
| Categoria | Classificação das movimentações financeiras |
| FormaPagamento | Identificação do meio de pagamento |
| Lancamento | Registro de receitas e despesas |

Cada lançamento está relacionado a uma categoria e a uma forma de pagamento. Os relacionamentos são do tipo 1:N e sua integridade é controlada pela aplicação. Categorias e formas de pagamento utilizadas em lançamentos não podem ser excluídas enquanto houver registros associados. Valores monetários são armazenados em centavos inteiros.

O saldo atual é calculado pela diferença entre receitas recebidas e despesas pagas. O saldo previsto considera também os lançamentos pendentes.

## Como executar

1. Instale o Visual Studio com a carga de trabalho de desenvolvimento .NET MAUI, o SDK .NET 10 e os componentes da plataforma desejada.
2. Clone ou baixe o repositório e abra `ControleDespesas.slnx`.
3. Restaure os pacotes NuGet pelo Gerenciador de Soluções.
4. Selecione um dispositivo Android (emulador ou aparelho configurado) ou Windows Machine.
5. Pressione `F5` para compilar e executar.

Não é necessário criar ou configurar o banco SQLite manualmente. Na primeira utilização com banco vazio, são inseridos sete categorias, cinco formas de pagamento e seis lançamentos fictícios. Os registros existentes são preservados nas próximas execuções.

## Utilização

Na tela inicial, acesse as categorias e formas de pagamento para consultar ou cadastrar opções. Em **Resumo e lançamentos**, utilize a aba **Lançamentos** para registrar movimentações e a aba **Resumo** para consultar os valores consolidados. Selecione um registro para acessar as operações de edição, exclusão ou alteração de situação. Os filtros de pesquisa podem ser utilizados em conjunto.

## Documentação

- [Relatório final — descrição do sistema e capturas de tela](Documentacao/Relatorio_Final_ControleDespesas.pdf)
- [Diagrama Entidade-Relacionamento — DER](Documentacao/DER.pdf)

As capturas do relatório foram obtidas durante a demonstração na versão Windows. O código possui alvo Android, mas a execução e o Toast nessa plataforma não estão comprovados pelas capturas apresentadas.

## Finalidade

Projeto acadêmico destinado à aplicação dos conceitos de interface gráfica, navegação, CRUD, persistência local e organização de código abordados na disciplina de Desenvolvimento Mobile.
