💰 Gerenciamento Financeiro

Sistema desenvolvido para controle de finanças pessoais, permitindo o registro, acompanhamento e organização de ganhos e despesas de forma simples e eficiente.

📌 Funcionalidades
- Cadastro de receitas e despesas
- Classificação por categorias
- Listagem de transações
- Filtros por tipo, data e categoria
- Visualização de saldo

🛠️ Tecnologias Utilizadas
- C# / ASP.NET Core
- Entity Framework Core
- SQL Server

⚙️ Pré-requisitos

Antes de executar o projeto, você precisa ter instalado:

- .NET SDK
- SQL Server
- (Opcional) Visual Studio ou Visual Studio Code

 🚀 Como Executar o Projeto
1. Clone o repositório:
git clone https://github.com/ssamyass/GerenciamentoFinanceiro.git

3. Acesse a pasta do projeto:
cd GerenciamentoFinanceiro

3. Configure a string de conexão no arquivo appsettings.json:
"ConnectionStrings": {
  "DefaultConnection": "Server=SEU_SERVIDOR;Database=GerenciamentoFinanceiro;Trusted_Connection=True;TrustServerCertificate=True;"
}

4. Execute as migrations (se estiver usando Entity Framework):
dotnet ef database update

6. Execute o projeto:
dotnet run
