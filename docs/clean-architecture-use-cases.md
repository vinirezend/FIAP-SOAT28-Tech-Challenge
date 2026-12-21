# Migração para Clean Architecture (use cases)

Guia de referência da migração dos *services* da `Oficina.Application` para **casos de uso** no estilo Clean Architecture. A migração está **completa** (ver seção 9) — não há mais nenhum `IXxxService` fazendo o papel de controller/regra de negócio. Use este documento para:

- entender como uma requisição atravessa as camadas e por que o código está organizado assim;
- servir de molde ao criar um módulo novo (o padrão aqui descrito é o que se espera de qualquer feature nova).

**Módulos de referência (use como exemplo):**

| Módulo | Por que olhar | Onde |
|---|---|---|
| Cliente | CRUD simples: o molde para Veículo, Serviço, Insumo, Colaborador e Status | `Oficina.Application/UseCases/Clientes` |
| Acompanhamento da OS | Orquestração: dois use cases que compartilham código, porta para envio de e-mail, regra no Domain | `Oficina.Application/UseCases/Acompanhamento` |
| Orçamento | Porta técnica reaproveitada por dois módulos (`INotificadorCliente`), dois componentes compartilhados (`MontadorOrcamento`, `ColaboradorResponsavelOrcamento`) | `Oficina.Application/UseCases/Orcamentos` |
| Ordem de Serviço | O mais complexo: 17 ações, sub-recursos (serviços/insumos da OS), e um use case (`AlterarStatusOrdemServicoUseCase`) que integra com outro módulo (Orçamento) só via portas, sem chamar use case de use case | `Oficina.Application/UseCases/OrdensServico` |

---

## 1. Camadas e regra de dependência

```mermaid
flowchart TB
    subgraph API["Oficina.Api"]
        direction TB
        CTRL["Controllers + [FromServices]"]
        PRES["Presenters"]
        REQ["Requests e Responses"]
    end

    subgraph INFRA["Oficina.Infrastructure (detalhes técnicos)"]
        direction TB
        REPOIMPL["Repositórios (Dapper)"]
        NOTIF["NotificadorCliente"]
        TEC["JWT, SMTP, links assinados"]
    end

    subgraph APP["Oficina.Application (regras da aplicação)"]
        direction LR
        UC["Use cases<br/>(interactors)"]
        IUC["Interfaces<br/>(input boundary)"]
        DTO["Dtos<br/>(Input e Output)"]
        PORT["Portas<br/>(ex.: INotificadorCliente)"]
    end

    subgraph DOM["Oficina.Domain (regras de negócio)"]
        direction LR
        ENT["Entidades<br/>(OrdemServico, Cliente)"]
        VO["Value objects<br/>(Email, Placa, EtapaOrdemServico)"]
        IREPO["Interfaces de repositório"]
    end

    API -->|depende de| APP
    APP -->|depende de| DOM
    NOTIF -.->|implementa| PORT
    REPOIMPL -.->|implementa| IREPO
```

> Seta sólida: "depende de / chama". Seta tracejada: "implementa a interface".

**Regra de dependência:** as setas apontam sempre para dentro. O Domain não conhece ninguém, e a Application conhece só o Domain. A Infrastructure **implementa** as interfaces definidas pela Application e pelo Domain, sem nunca ser chamada diretamente por elas.

| Camada | O que fica aqui | O que **não** fica aqui |
|---|---|---|
| **Domain** | Regras de negócio válidas para qualquer aplicação: validação, transições de status, cálculo das etapas da OS | Acesso a dados, textos de tela, HTTP |
| **Application** | Regras da aplicação: orquestrar repositórios e portas, validar pré-condições do caso de uso | SQL, HTML, rotas, textos exibidos ao usuário |
| **Api** | Converter HTTP em Input e Output em Response, além de nomes e descrições para exibição | Regra de negócio, acesso a repositório |
| **Infrastructure** | Detalhes técnicos: banco, SMTP, JWT, links assinados | Regra de negócio |

---

## 2. Fluxo de uma requisição

Exemplo: `POST /api/cliente`

```
ClienteController.AdicionarAsync(ClienteCreateRequest, [FromServices] ICadastrarClienteUseCase)
   │  1. Request HTTP → Input            new CadastrarClienteInput(...)
   ▼
CadastrarClienteUseCase.ExecutarAsync(input)
   │  2. Cria a entidade (as validações ficam nos value objects/entidade)
   │  3. Persiste pela interface         IClienteRepository.AdicionarAsync
   │  4. Entidade → Output               ClienteOutput.De(cliente)
   ▼
ClientePresenter.ParaResponse(output)
   │  5. Output → Response HTTP
   ▼
TypedResults.Created(...)
```

O controller **não** contém regra nenhuma, e o use case **não** sabe que existe HTTP.

---

## 3. Estrutura de pastas e nomes

```
Oficina.Application/UseCases/<Feature>/
  Interfaces/                     ← contratos (Input Boundary)
    I<Acao><Entidade>UseCase.cs
  Dtos/                           ← dados de entrada e saída
    <Acao><Entidade>Input.cs
    <Entidade>Output.cs
  <Acao><Entidade>UseCase.cs      ← implementação (Interactor)

Oficina.Api/Presenters/
  <Entidade>Presenter.cs          ← Output → Response
```

| Item | Convenção | Exemplo |
|---|---|---|
| Use case | `<Verbo><Entidade>UseCase`, uma ação do usuário | `CadastrarClienteUseCase`, `ListarClientesUseCase` |
| Método | Sempre `ExecutarAsync` | `ExecutarAsync(input, cancellationToken)` |
| Contrato | `I` + nome do use case, em `Interfaces/` | `ICadastrarClienteUseCase` |
| Entrada | `<Verbo><Entidade>Input`, `sealed record` | `CadastrarClienteInput` |
| Saída | `<Entidade>Output`, `sealed record` | `ClienteOutput` |
| Namespace | Segue a pasta | `Oficina.Application.UseCases.Clientes.Dtos` |
| Arquivos | Um tipo por arquivo, com o nome do tipo | — |

Consultas simples (por id, por documento) recebem o valor direto (`int`, `string`), sem um Input próprio.

---

## 4. Decisões e por quê

| # | Decisão | Por quê |
|---|---|---|
| 1 | **Um use case por ação do usuário**, e não um service por entidade | Cada classe tem uma responsabilidade, e o nome da pasta já diz o que o sistema faz. Os services antigos cresciam sem limite (o de OS tem quase 400 linhas). |
| 2 | **Uma interface por use case** | É o *Input Boundary*: o controller depende do contrato, o que permite testá-lo com mocks. |
| 3 | **Input e Output são `sealed record` imutáveis**, sem atributos de framework | São dados puros que atravessam a fronteira. Validação de HTTP (`[Required]`) fica no Request da Api; validação de negócio fica no Domain. |
| 4 | **O Output carrega só dados, não textos de tela** | Por exemplo, `StatusOs` em vez de "Em diagnóstico". Quem decide como exibir é o presenter. Mudar ou traduzir um texto não mexe no use case. |
| 5 | **O use case retorna o Output, e o controller chama o presenter** | É uma variação pragmática do *Output Boundary* do livro e combina melhor com `TypedResults`. O presenter é um mapper estático na Api. |
| 6 | **Use case não chama outro use case** | Quando dois precisam da mesma lógica, ela vai para um componente compartilhado na própria pasta. Exemplo: `MontadorAcompanhamentoOrdemServico`, usado por `Obter` e por `Enviar`. |
| 7 | **Serviços técnicos viram portas** | Envio de e-mail, links e templates são detalhes. A Application define a interface (`INotificadorCliente`) e a Infrastructure implementa. O use case não sabe de HTML, template nem rota. |
| 8 | **Regra que vale para a entidade fica na entidade** | Exemplo: etapas do fluxo e recusa do orçamento são `OrdemServico.ObterEtapas` e `OrcamentoFoiRecusado`. São testáveis sem mock. |
| 9 | **Injeção do use case por action com `[FromServices]`** | Cada requisição resolve só o use case que vai rodar, e o controller não acumula dependências no construtor. Ordem dos parâmetros: dados da requisição, use case, `CancellationToken`. |
| 10 | **"Não encontrado" sinalizado por retorno** | Consultas e atualização retornam `null`; remoção retorna `bool`. O controller transforma isso em 404 com a mesma mensagem de antes. |
| 11 | **O contrato HTTP não muda na migração** | Mesmas rotas, status, corpo e mensagens. Os testes BDD (`Oficina.IntegrationTests`) devem passar sem alteração e são a rede de segurança. |
| 12 | **Sem `ArgumentNullException.ThrowIfNull` em código novo** | O projeto usa `Nullable` habilitado, então os parâmetros já são não-nuláveis. |

---

## 5. Passo a passo para migrar um service

Use o módulo **Cliente** como molde. Para serviços com orquestração, veja **Acompanhamento**; para portas técnicas reaproveitadas entre módulos e sub-recursos, veja **Orçamento** e **Ordem de Serviço**.

1. **Liste as ações** do `I<X>Service`. Cada método público vira um use case. Métodos que só existem para serem usados por outros métodos viram um componente compartilhado ou vão para a entidade.
2. **Crie os Dtos** em `UseCases/<Feature>/Dtos`: um `Input` por comando e um `Output` só com dados, com um `static De(Entidade)` quando o mapeamento for direto.
3. **Crie as interfaces** em `UseCases/<Feature>/Interfaces`, com método `ExecutarAsync`.
4. **Implemente os use cases** como `sealed class` com primary constructor, dependendo só de repositórios e portas.
   - Encontrou uma regra que é da entidade? Mova para o Domain.
   - Encontrou texto de tela? Mova para o presenter ou o template.
   - Encontrou chamada a outro service? Extraia um componente compartilhado ou crie uma porta.
5. **Crie o presenter** em `Oficina.Api/Presenters/<Entidade>Presenter.cs`.
6. **Ajuste o controller:** remova o service do construtor, receba o use case por action com `[FromServices]` e use o presenter. Mantenha rotas, status e mensagens.
7. **Registre na injeção de dependência**, em `AddUseCases()` (`Oficina.Api/Extensions/DependencyInjectionExtensions.cs`). Portas implementadas na Infra vão em `AddResources()`.
8. **Remova o antigo:** o `<X>Service`, o `I<X>Service`, os DTOs que ficaram sem uso e o registro em `AddApplicationServices()`.
9. **Migre os testes** (veja a seção 6).
10. **Valide:** `dotnet build`, `dotnet test Oficina.Tests` e `dotnet test Oficina.IntegrationTests` (precisa de Docker).

### Checklist do PR

- [ ] Nenhum arquivo em `UseCases/` referencia `Templates`, `Microsoft.AspNetCore` ou a Infrastructure
- [ ] O controller não injeta nada no construtor e não acessa repositório
- [ ] Nenhum use case depende de outro use case
- [ ] O Output não contém textos de exibição
- [ ] Um tipo por arquivo, com o namespace seguindo a pasta
- [ ] O service antigo, a interface e o registro na DI foram removidos
- [ ] Os testes unitários e os BDD passam, e o contrato HTTP não mudou

---

## 6. Testes

| O que | Onde | Como |
|---|---|---|
| Regra da entidade | `Oficina.Tests/Domain/Entities` | Sem mock: cria a entidade e verifica o resultado |
| Use case | `Oficina.Tests/Application/UseCases/<Feature>` | Mock dos repositórios e portas (Moq) |
| Componente compartilhado | Mesma pasta do use case | Mock dos repositórios. Nos testes dos use cases que o usam, ele próprio é mockado |
| Implementação de porta | `Oficina.Tests/Infraestructure/Resources` | Mock da dependência técnica |
| Controller e presenter | `Oficina.Tests/Api/Controllers` | `new Controller()` sem argumentos, com o mock do use case passado na chamada da action |

Exemplo de teste de controller:

```csharp
_obterPorIdMock.Setup(u => u.ExecutarAsync(1, _ct)).ReturnsAsync(output);

var result = await _sut.ObterPorIdAsync(1, _obterPorIdMock.Object, _ct);

Assert.IsType<Ok<ClienteResponse>>(result.Result);   // verifique result.Result, não um TypedResults novo
```

---

## 7. Exemplo de orquestração: envio do acompanhamento

```mermaid
flowchart TD
    CTRL["AcompanhamentoOrdemServicoController<br/>POST /envio"]
    UC["EnviarAcompanhamentoOrdemServicoUseCase<br/>exige e-mail do cliente"]
    MONT["MontadorAcompanhamentoOrdemServico<br/>reúne OS, veículo, cliente e histórico"]
    PORT["INotificadorCliente<br/>porta da Application"]
    REPO["Repositórios<br/>via interface"]
    OS["OrdemServico<br/>ObterEtapas / OrcamentoFoiRecusado"]
    NOTIF["NotificadorCliente (Infra)<br/>template, assunto, rota, link assinado"]

    CTRL --> UC
    UC --> MONT
    UC --> PORT
    MONT --> REPO
    MONT --> OS
    NOTIF -.->|implementa| PORT

    classDef api fill:#F1EFE8,stroke:#5F5E5A,color:#2C2C2A
    classDef app fill:#EEEDFE,stroke:#534AB7,color:#26215C
    classDef dom fill:#E1F5EE,stroke:#0F6E56,color:#04342C
    class CTRL,REPO,NOTIF api
    class UC,MONT,PORT app
    class OS dom
```

> Cinza: Api e Infrastructure. Roxo: Application. Verde: Domain.

O use case tem cerca de 10 linhas e não sabe que existe template, HTML ou rota.

---

## 8. Pendências conhecidas

Itens identificados na avaliação da arquitetura e ainda não resolvidos. Considere-os ao migrar os próximos módulos.

| Pendência | Situação atual | Direção |
|---|---|---|
| Exceções genéricas | Regras lançam `InvalidOperationException`/`ArgumentException`, e o `GlobalExceptionHandler` converte qualquer uma delas em 400 com a mensagem original | Criar `DomainException` e `BusinessException`/`NaoEncontradoException` e mapear só essas |
| `Templates` na Application | Nenhum use case depende deles. A pasta continua no projeto porque `NotificadorCliente` (Infra) ainda a usa — e isso é esperado, Infra pode depender de Application | Mover para Infra é opcional agora; não há mais nada forçando isso |
| `EnvioLinkAssinadoService` | ✅ Resolvido: `INotificadorCliente` ganhou `EnviarOrcamentoAsync`, implementado em `NotificadorCliente`. O service em si continua na Application — é um port técnico (gera link + envia e-mail) legitimamente usado só pela Infra (`NotificadorCliente`) agora que `OrcamentoService` foi removido | Mover pra Infra é um reposicionamento opcional, não uma remoção |
| Rota escrita à mão na Infra | `NotificadorCliente` repete `/api/acompanhamento-ordem-servico/{id}/cliente` e, agora também, `/api/orcamento/{id}/aprovar\|recusar` | A rota deve vir da Api (constante compartilhada ou `LinkGenerator`) |
| Nomes de DTO | ✅ Resolvido: `LinkAssinadoDTO` virou `LinkAssinadoOutput` (`sealed record`, `init`), usado por `INotificadorCliente`, `IEnviarAcompanhamentoOrdemServicoUseCase` e `IEnviarOrcamentoUseCase`. Ainda coexistem `Api/DTO`, `Application/DTOs` (DTOs técnicos compartilhados, como `EnvioLinkAssinadoDTO`/`EmailDTO`) e `UseCases/*/Dtos` — isso é esperado, cada pasta tem um papel diferente | — |
| Namespaces dos testes | Os testes de Cliente usam `Oficina.Application.Tests...`, e os de Acompanhamento usam `Oficina.Tests...` | Seguir a pasta: `Oficina.Tests.Application.UseCases.<Feature>` |
| Interfaces de repositório no Domain | No livro, o gateway pertence à camada de use case | Opcional. A dependência já aponta para dentro |

## 9. Status da migração

| Service | Status |
|---|---|
| `ClienteService` | ✅ Migrado |
| `AcompanhamentoOrdemServicoService` | ✅ Migrado |
| `VeiculoService`, `ServicoService`, `InsumoService`, `ColaboradorService`, `StatusService` | ✅ Migrados |
| `OrcamentoController`/casos de uso de Orçamento | ✅ Migrado (`UseCases/Orcamentos`, com `MontadorOrcamento` e `ColaboradorResponsavelOrcamento` como componentes compartilhados) |
| `OrcamentoService` (antigo) | ✅ Removido — `IOrcamentoService`/`OrcamentoService` não existem mais |
| `OrdemServicoController`/casos de uso de Ordem de Serviço | ✅ Migrado (`UseCases/OrdensServico` — nome no plural pra não colidir com a entidade `OrdemServico`). `AlterarStatusOrdemServicoUseCase` dispara o e-mail automático do orçamento via `IMontadorOrcamento`/`INotificadorCliente` direto, sem depender de nenhum service antigo. `IOrdemServicoService`/`OrdemServicoService` removidos. Testes unitários dos 17 use cases e do controller, completos |
| Autenticação (`TokenGenerator.ValidarCredenciais`) | ✅ Migrado para `AutenticarUsuarioUseCase`. `ITokenGenerator` ficou só com `GerarTokenAcesso` (assinar o JWT); `TokenDTO`/`UsuarioCredenciaisDTO` removidos |
| `UsuarioController` → `IUsuarioRepository` | ✅ Migrado para `ObterUsuarioPorIdUseCase` |
