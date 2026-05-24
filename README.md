# SecureFile Cloud

Protótipo em **C# com .NET 9** para armazenamento seguro de arquivos, com upload, download, validação por token, auditoria por middleware, CORS e metadados em memória.

## 1. Como criar/abrir no Visual Studio

Se você quiser criar do zero no Visual Studio:

1. Abra o **Visual Studio**.
2. Clique em **Create a new project**.
3. Escolha **ASP.NET Core Web API**.
4. Nome sugerido do projeto: `SecureFileCloud`.
5. Framework: **.NET 9.0**.
6. Deixe marcada a opção de usar controllers, se ela aparecer.
7. Crie as pastas e arquivos conforme a seção **Estrutura do projeto** abaixo.

Se quiser abrir esta versão pronta:

1. Abra o Visual Studio.
2. Clique em **Open a project or solution**.
3. Abra o arquivo `SecureFileCloud.csproj`.
4. Execute com o perfil `https`.

## 2. NuGets necessários

Para esta versão com Swagger, é necessário instalar:

```bash
dotnet add package Swashbuckle.AspNetCore
```

No Visual Studio, você também pode instalar assim:

1. Clique com o botão direito no projeto `SecureFileCloud`.
2. Escolha **Manage NuGet Packages**.
3. Pesquise por `Swashbuckle.AspNetCore`.
4. Clique em **Install**.

Este pacote adiciona:

- geração do documento OpenAPI em `/swagger/v1/swagger.json`;
- tela visual do Swagger em `/swagger`;
- botão **Authorize** para informar o token.

O restante do projeto usa recursos que já vêm no ASP.NET Core pelo `Microsoft.NET.Sdk.Web`, como:

- Controllers;
- `IFormFile`;
- filtros de ação;
- middlewares;
- logging com `ILogger`;
- CORS;
- injeção de dependência.

## 3. Configurações principais

Arquivo: `appsettings.json`

```json
{
  "Seguranca": {
    "NomeCabecalhoToken": "X-Token-Acesso",
    "TokenDeAcesso": "secure-file-cloud-token"
  },
  "Armazenamento": {
    "PastaStorage": "Storage",
    "TamanhoMaximoBytes": 5242880
  },
  "Cors": {
    "OrigemPermitida": "https://localhost:7001"
  }
}
```

O token de acesso usado nos testes deve ser enviado no header:

```http
X-Token-Acesso: secure-file-cloud-token
```

## 4. Estrutura do projeto

```text
SecureFileCloud/
  Controllers/
    ArquivoController.cs
  Configuracoes/
    ArmazenamentoOptions.cs
    CorsAplicacaoOptions.cs
    SegurancaOptions.cs
  DTOs/
    ArquivoUploadRequisicao.cs
    ArquivoResumoResposta.cs
    ArquivoUploadResposta.cs
  Filtros/
    ValidadorDeChaveAttribute.cs
    ValidadorDeChaveFilter.cs
  Middlewares/
    AuditoriaDeTrafegoMiddleware.cs
  Models/
    Arquivo.cs
    ArquivoDownload.cs
  Repositorios/
    IRepositorioArquivos.cs
    RepositorioArquivosEmMemoria.cs
  Services/
    IArmazenamentoArquivoService.cs
    ArmazenamentoArquivoService.cs
    INomeSeguroService.cs
    NomeSeguroComGuidService.cs
  Storage/
  Program.cs
  appsettings.json
```

## 5. O que cada parte faz

### `Program.cs`

É o ponto de entrada da aplicação.

Responsabilidades:

- registra controllers;
- registra serviços na injeção de dependência;
- configura CORS;
- ativa o middleware de auditoria;
- mapeia as rotas da API.

### `ArquivoController.cs`

Controller principal da API.

Rotas:

- `POST /arquivo/enviar`: recebe um arquivo via formulário.
- `GET /arquivo/baixar/{id:guid}`: baixa um arquivo pelo ID.
- `GET /arquivo`: lista os arquivos enviados durante a execução atual.

O controller não salva arquivo diretamente. Ele chama `IArmazenamentoArquivoService`, respeitando o princípio da responsabilidade única.

### `AuditoriaDeTrafegoMiddleware.cs`

Middleware global, como um "radar de tráfego".

Ele:

- mede o tempo de resposta da requisição;
- registra método HTTP, rota, status code e tempo no console;
- bloqueia requisições maiores que 5 MB antes de chegarem ao controller.

### `ValidadorDeChaveAttribute.cs` e `ValidadorDeChaveFilter.cs`

Filtro de segurança por token.

O atributo `[ValidadorDeChave]` é colocado nas actions protegidas.

O filtro verifica se existe o header:

```http
X-Token-Acesso: secure-file-cloud-token
```

Se o token estiver ausente ou incorreto, a action nem é executada.

### `ArmazenamentoArquivoService.cs`

Serviço responsável por salvar e recuperar arquivos.

Ele:

- cria a pasta `Storage`, caso ela não exista;
- salva o arquivo com nome seguro;
- usa `async/await` para operações de disco;
- registra metadados no repositório em memória;
- abre o arquivo para download.

### `NomeSeguroComGuidService.cs`

Cria um nome seguro para salvar no disco.

Exemplo:

```text
relatorio-final.pdf
```

vira algo como:

```text
9f2c9f8b0d244b1f8b2c8dc5f1b7e712.pdf
```

Assim, o servidor não revela facilmente o nome original do arquivo.

### `RepositorioArquivosEmMemoria.cs`

Guarda os metadados dos arquivos em um:

```csharp
Dictionary<string, Arquivo>
```

Os dados ficam apenas em memória. Se a aplicação for encerrada, os metadados são perdidos, mesmo que os arquivos continuem na pasta `Storage`.

## 6. Como testar

Execute o projeto no Visual Studio. Pela configuração atual, ele deve abrir em:

```text
https://localhost:7248
```

Com Swagger configurado, o Visual Studio deve abrir diretamente em:

```text
https://localhost:7248/swagger
```

Para testar pelo Swagger:

1. Clique no botão **Authorize**.
2. No campo de valor, digite apenas o token, sem usuario e sem senha:

```text
secure-file-cloud-token
```

Nao digite `X-Token-Acesso:` nesse campo. O Swagger ja sabe que esse e o nome do header.

3. Clique em **Authorize** e depois em **Close**.
4. Abra `POST /arquivo/enviar`, clique em **Try it out**, selecione um arquivo e execute.
5. Copie o `id` retornado.
6. Abra `GET /arquivo/baixar/{id}`, clique em **Try it out**, cole o `id` e execute.

Se ainda aparecer `401 Unauthorized`, pare a execucao no Visual Studio, use **Build > Rebuild Solution** e rode novamente. Isso garante que o Swagger esteja usando a configuracao corrigida de autorizacao.

### Testar upload com curl

Troque o caminho do arquivo pelo arquivo que você quiser enviar:

```bash
curl -k -X POST "https://localhost:7248/arquivo/enviar" -H "X-Token-Acesso: secure-file-cloud-token" -F "arquivo=@C:\Temp\teste.pdf"
```

A resposta trará um `id` e uma `rotaDownload`.

### Testar listagem

```bash
curl -k "https://localhost:7248/arquivo" -H "X-Token-Acesso: secure-file-cloud-token"
```

### Testar download

Substitua `{id}` pelo ID retornado no upload:

```bash
curl -k -L "https://localhost:7248/arquivo/baixar/{id}" -H "X-Token-Acesso: secure-file-cloud-token" -o arquivo-baixado.pdf
```

### Testar bloqueio por token

Faça uma chamada sem o header `X-Token-Acesso`.

Resultado esperado:

```http
401 Unauthorized
```

### Testar bloqueio de tamanho

Envie um arquivo maior que 5 MB.

Resultado esperado:

```http
413 Payload Too Large
```

## 7. Relação com SOLID

- **S - Single Responsibility Principle:** controller controla HTTP; service cuida do armazenamento; repository cuida dos metadados; middleware cuida da auditoria; filtro cuida da validação de token.
- **O - Open/Closed Principle:** para mudar a estratégia de nome seguro, crie outra implementação de `INomeSeguroService` sem alterar o controller.
- **L - Liskov Substitution Principle:** qualquer implementação de `IRepositorioArquivos` ou `IArmazenamentoArquivoService` pode substituir a atual se respeitar o contrato.
- **I - Interface Segregation Principle:** as interfaces são pequenas e específicas.
- **D - Dependency Inversion Principle:** o controller depende de interfaces, não de classes concretas.

## 8. Pontos importantes para apresentar

- O middleware roda antes do controller e pode bloquear requisições grandes.
- O filtro roda antes da action e impede acesso sem token válido.
- O upload usa `IFormFile`.
- O download retorna `FileResult`.
- O nome salvo no disco é diferente do nome original.
- Os metadados ficam em memória usando `Dictionary<string, Arquivo>`.
- As operações de arquivo usam `async/await`.
- O `ILogger` registra início de upload e falhas de download.
