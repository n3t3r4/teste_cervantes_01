Aplicação desktop desenvolvida em **C# (Windows Forms)** com **PostgreSQL**, atendendo aos requisitos do teste técnico:

- Cadastro com campo texto e campo numérico  
- Validações feitas no banco de dados  
- Registro automático de logs (INSERT, UPDATE, DELETE)  
- Aplicação acessa apenas a tabela principal (`cadastro`)  


Tecnologias Utilizadas:

- C# (.NET Framework / Windows Forms)
- PostgreSQL
- Npgsql (Driver PostgreSQL para .NET)
- Visual Studio

Todas as querys para a criaçao do banco de dados estão disponíveis no arquivo `database.sql`.

O banco de dados possui:

- Tabela **`cadastro`** onde estão os dados principais da aplicação;
- Tabela **`log_operacoes`** onde estão os registros automáticos de alterações;

O **executável** do projeto está dentro da pasta **`build`**.

Caso precise modificar, a string de conexão com o banco de dados está dentro do arquivo `database.cs`.

Documentações Utilizadas

PostgreSQL
https://www.postgresql.org/docs/

Npgsql (.NET PostgreSQL Driver)
https://www.npgsql.org/doc/

Microsoft — Windows Forms
https://learn.microsoft.com/dotnet/desktop/winforms/

Microsoft — C#
https://learn.microsoft.com/dotnet/csharp/

SQL Constraints
https://www.postgresql.org/docs/current/ddl-constraints.html

PostgreSQL Triggers
https://www.postgresql.org/docs/current/sql-createtrigger.html