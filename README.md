# MyBookStore - Como executar e visualizar

Breve instrução para executar a API e visualizar o portfolio (documentação) via Swagger.

Requisitos
- .NET 10 SDK instalado
- (Opcional) Visual Studio 2022/2026 ou outro editor que suporte .NET

Executando localmente (CLI)
1. Abra um terminal na raiz do projeto (`D:\estudos\MyBookStore`):
   - `cd D:\estudos\MyBookStore`
2. Restaurar dependências e build:
   - `dotnet restore`
   - `dotnet build`
3. Executar a aplicação:
   - `dotnet run`

Executando no Visual Studio
1. Abra a solução/projeto em Visual Studio.
2. Selecione o perfil de execução `https` ou `http` (veja `Properties/launchSettings.json`).
3. Pressione F5 ou clique em "Run".

URLs de acesso (padrão do projeto)
- Swagger UI (documentação e teste dos endpoints):
  - `https://localhost:7097/swagger`
  - ou `http://localhost:5099/swagger`

Como visualizar o portfolio / API
- Abra o Swagger UI (uma das URLs acima). Ele lista todos os endpoints disponíveis e permite testar requisições diretamente do navegador.

Endpoints principais
- `GET /api/books` - lista todos os livros
- `GET /api/books/{id}` - obtém um livro por id
- `POST /api/books` - registra um novo livro
- `PUT /api/books/{id}` - atualiza um livro existente
- `DELETE /api/books/{id}` - remove um livro

Exemplo de payload JSON para `POST` / `PUT`:
```
{
  "title": "Meu Livro",
  "author": "Autor Exemplo",
  "gender": "Ficcao",
  "price": 29.9,
  "stock": 10
}
```

Notas
- O projeto já inclui integração com Swagger para facilitar a visualização e testes.
- Se usar portas diferentes, verifique `Properties/launchSettings.json`.

Problemas? Abra uma issue ou me descreva o erro e eu ajudo.
