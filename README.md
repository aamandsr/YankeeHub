# **YankeeHub**

Aplicação web para cadastrar empresas e seus responsáveis, além de acompanhar ordens de serviço, itens, pagamentos e histórico de atendimento.

> **Tecnologias:** ASP.NET Core MVC · .NET 10 · MySQL · Entity Framework Core · Razor

## **✨ Funcionalidades**

- Cadastro, edição e consulta de clientes/empresas com responsável opcional.
- Histórico de ordens de serviço por responsável, situação, data e número.
- Criação de ordens de serviço com código gerado automaticamente.
- Inclusão de itens e serviços em ordens abertas, inclusive com valor zero.
- Painel de ordens abertas com pesquisa por empresa, responsável ou código e filtro por período.
- Encerramento de ordens com registro automático da data e hora.
- Lista de ordens encerradas com pagamento pendente e opção para marcá-las como pagas.
- Interface responsiva para celulares e computadores.

## **🧰 Requisitos**

- .NET 10 SDK.
- MySQL 8.0 ou compatível.
- phpMyAdmin ou outro cliente MySQL (opcional, para administrar o banco).

## **🚀 Começando**

### **1. Prepare o banco**

Conecte-se ao MySQL por um cliente de sua preferência e execute o conteúdo de [`DatabaseScript.sql`](DatabaseScript.sql). O script cria o banco `YankeeHub` e as tabelas `Clientes`, `OrdensDeServico` e `ItensDeServico`, caso ainda não existam.

O projeto usa Entity Framework Core com o provedor MySQL. As tabelas são preparadas pelo script SQL; a aplicação não cria nem altera o banco automaticamente e não requer migrations. A OS mantém a chave estrangeira obrigatória `ClienteId` para `Clientes`; o campo `Responsavel` no cadastro de clientes é opcional.

#### Atualizar um banco já existente

Em instalações anteriores, aplique estas alterações uma única vez antes de atualizar a aplicação. A relação `OrdensDeServico.ClienteId` com `Clientes.Id` não é alterada:

```sql
ALTER TABLE Clientes
    CHANGE COLUMN Nome Responsavel VARCHAR(100) NULL;

UPDATE OrdensDeServico
SET Codigo = CONCAT('OS - ', Id);
```

### **2. Configure a conexão**

Na pasta do projeto, salve a connection string com .NET User Secrets. Assim, a senha fica fora dos arquivos versionados:

```powershell
dotnet user-secrets set "ConnectionStrings:MySql" "Server=localhost;Port=3306;Database=YankeeHub;User ID=SEU_USUARIO;Password=SUA_SENHA;"
```

Substitua `SEU_USUARIO` e `SUA_SENHA` pelos dados do seu ambiente MySQL. A aplicação espera a chave `ConnectionStrings:MySql` e informa explicitamente quando ela não está configurada. Em ambientes fora de desenvolvimento, configure a variável de ambiente `ConnectionStrings__MySql`.

### **3. Restaure e execute**

```powershell
dotnet restore
dotnet run
```

Abra no navegador o endereço informado pelo `dotnet run`.

## **🧾 Como funcionam as ordens de serviço**

Cada ordem recebe um código gerado automaticamente no formato `OS - [id da OS]` e mantém um cliente/empresa obrigatório. O responsável no cadastro do cliente é opcional; ao criar uma OS pela tela de detalhes do cliente, esse cliente já vem selecionado e seu responsável cadastrado é exibido. A empresa aparece em destaque antes do responsável. Ordens abertas aceitam novos itens e podem ser editadas para alterar o cliente vinculado.

Ao encerrar uma ordem, o sistema registra a data e hora do fechamento e bloqueia a inclusão de itens. Ordens encerradas e não pagas podem ser reabertas; nesse caso, a data de fechamento é apagada. Ordens encerradas com pagamento pendente aparecem no painel próprio e podem ser marcadas como pagas.

## **🗂️ Organização do projeto**

**Pasta/arquivo** | **Responsabilidade**
--- | ---
[`Controllers/`](Controllers/) | Recebe as requisições MVC e coordena as operações da aplicação.
[`Data/`](Data/) | Contém o contexto do Entity Framework e o acesso às tabelas do MySQL.
[`Models/`](Models/) | Define as entidades e os modelos usados pelas páginas.
[`Services/`](Services/) | Implementa as operações de clientes e ordens de serviço.
[`Views/`](Views/) | Renderiza as páginas Razor e os formulários.
[`wwwroot/`](wwwroot/) | Contém os arquivos locais de CSS e JavaScript.
[`Program.cs`](Program.cs) | Configura serviços, conexão com o banco, pipeline HTTP e rota padrão.

## **🔒 Observações**

- As credenciais locais são armazenadas em .NET User Secrets e não devem ser incluídas no GitHub.
- O projeto ainda não possui autenticação. Disponibilize-o apenas em uma rede confiável até que a autenticação seja adicionada.
