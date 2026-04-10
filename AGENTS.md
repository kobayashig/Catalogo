# AGENTS.md

## Objetivo do projeto

Este repositório implementa uma API .NET para gerenciamento de clientes, produtos e usuários.
Toda alteração deve preservar:

- Clean Architecture
- princípios SOLID
- Clean Code
- separação clara entre regras de negócio, casos de uso, infraestrutura e camada HTTP

## Contexto das camadas

Use a estrutura atual do projeto como referência:

- `Catalogo.Domain`: entidades, contratos centrais, enums, erros de domínio e regras de negócio puras
- `Catalogo.Application`: casos de uso, handlers, DTOs, orquestração e contratos de aplicação
- `Catalogo.Infraestructure`: repositórios, segurança, configuração externa e integrações técnicas
- `Catalogo`: camada de entrada HTTP, controllers, composição da aplicação e configuração da API
- `Catalogo.Test`: testes automatizados

## Regra principal de dependência

As dependências sempre apontam para dentro.

- `Domain` não depende de nenhuma outra camada do projeto
- `Application` pode depender de `Domain`, mas nunca de `Infraestructure` ou da API
- `Infraestructure` pode depender de `Application` e `Domain` apenas para implementar contratos e compor serviços
- `Catalogo` pode depender das demais camadas para inicialização e exposição HTTP

Se uma mudança exigir que `Domain` conheça detalhes de banco, JWT, MongoDB, controller ou framework web, a solução está errada.

## Regras de arquitetura

- Coloque regra de negócio em `Domain` ou `Application`, nunca em controller ou repositório
- Controllers devem apenas receber a requisição, delegar para a aplicação e devolver resposta HTTP
- Repositórios devem persistir e recuperar dados, sem concentrar validações de negócio
- Serviços de infraestrutura devem implementar interfaces definidas nas camadas internas
- DTOs pertencem à camada `Application`; entidades de domínio não devem ser expostas diretamente pela API
- Mapeamentos entre DTOs e entidades devem ficar fora de controllers
- Configurações externas devem ficar em `Settings` e entrar por injeção de dependência

## SOLID na prática

- `S`: cada classe deve ter uma responsabilidade clara e pequena
- `O`: prefira extensão por novas implementações a alterar fluxos estáveis sem necessidade
- `L`: implementações concretas devem respeitar integralmente os contratos das interfaces
- `I`: interfaces devem ser específicas por caso de uso; evite contratos inchados
- `D`: dependa de abstrações em `Domain` ou `Application`, nunca de detalhes concretos de infraestrutura

## Clean Code

- Use nomes explícitos em português ou inglês, mas mantenha consistência dentro do arquivo e da feature
- Métodos devem ser curtos e com uma intenção única
- Evite comentários redundantes; prefira código autoexplicativo
- Evite duplicação de regra de negócio
- Trate erros com tipos e respostas consistentes
- Não misture autenticação, persistência e regra de negócio no mesmo método
- Não introduza acoplamento desnecessário entre `Cliente`, `Produto` e `Users`

## Convenções de nomenclatura

- Entidades de domínio devem representar conceitos de negócio e usar nomes estáveis
- Interfaces devem começar com `I` e refletir claramente a responsabilidade, como `IClienteRepository`
- Handlers devem ser nomeados por agregado ou fluxo, como `ClienteHandler`, `UserHandler` e `LoginHandler`
- DTOs devem indicar direção e intenção com sufixos como `Request`, `Response`, `GetResponse`, `PostRequest`, `PutResponse`
- Classes de configuração devem terminar com `Settings`
- Serviços técnicos de infraestrutura devem usar nomes explícitos, como `TokenManager` e `PasswordHasherService`
- Evite nomes genéricos como `Helper`, `Manager`, `Service` ou `Utils` quando a responsabilidade não estiver evidente

## Padrão para DTOs e casos de uso

- Requests e responses HTTP devem ficar em `Catalogo.Application/Dtos`
- Organize DTOs por contexto, como `Dtos/Cliente` e `Dtos/User`
- Cada operação externa deve ter DTO próprio quando o contrato variar
- Não reutilize DTO de escrita para leitura apenas por conveniência
- Casos de uso devem ser acessados por interfaces de aplicação, como `IClienteService`, `ILoginService` e `IUserService`
- Handlers devem orquestrar fluxo, chamar contratos de domínio e retornar DTOs prontos para a camada HTTP
- Conversões entre entidade e DTO devem ficar nas extensões ou mapeadores da camada `Application`

## Padrão para controllers

- Controllers não devem conter regra de negócio
- Controllers não devem acessar diretamente repositórios ou classes de infraestrutura
- Cada action deve fazer apenas:
  - receber request
  - validar contrato básico da entrada HTTP
  - delegar para a aplicação
  - traduzir resultado em resposta HTTP
- Não duplique tratamento de erro em cada action se ele puder ser centralizado
- Endpoints de autenticação devem continuar separados dos endpoints de cliente e usuário

## Padrão para domínio

- Entidades devem proteger invariantes importantes do negócio
- Regras centrais devem nascer no domínio quando não dependem de framework, banco ou HTTP
- Enums e tipos de erro devem ser usados para evitar strings mágicas espalhadas
- Interfaces em `Domain` devem representar necessidades do núcleo, não detalhes de implementação
- O domínio não deve conhecer DTO, controller, MongoDB, JWT ou configuração externa

## Padrão para infraestrutura

- Repositórios implementam contratos internos e não definem regra de negócio principal
- Código de MongoDB, autenticação, hash de senha e token deve permanecer em `Catalogo.Infraestructure`
- Classes em `Security` devem focar apenas em autenticação e autorização
- `SettingsMongoDb` e `JwtSettings` devem concentrar configuração tipada, sem lógica de negócio
- Não vaze tipos específicos de infraestrutura para `Domain`

## Tratamento de erros

- Prefira erros tipados e semanticamente claros em vez de mensagens soltas
- Use `ErrorType`, `ErrorBase` e contratos similares para manter padrão de falha
- Validações de negócio devem produzir erro consistente e previsível
- Controllers devem devolver códigos HTTP coerentes com o erro retornado pela aplicação
- Não esconda falhas com `catch` genérico sem contexto
- Não use exceção como fluxo normal de negócio quando uma resposta de domínio resolver melhor

## Convenções para novas features

Ao criar uma nova funcionalidade de cliente ou produto:

1. Defina ou ajuste a entidade e contratos centrais em `Domain` se houver regra de negócio nova
2. Crie os DTOs e handlers/casos de uso em `Application`
3. Implemente persistência ou integração em `Infraestructure`
4. Exponha a operação via controller na API
5. Registre dependências na composição da aplicação
6. Cubra o fluxo com testes

## Convenções específicas deste projeto

- Preserve o padrão existente de pastas por responsabilidade
- Mantenha `InjectionDependencyApplication` e `InjectionDependencyInfraestructure` como pontos centrais de registro
- Serviços de segurança como hash de senha e token devem permanecer em `Infraestructure/Security`
- Interfaces como repositórios, token manager e password hasher devem continuar como contratos internos
- Não mova lógica de autenticação para controllers
- Sempre que possível, padronize respostas da API por DTOs de request/response
- Ao adicionar suporte a produto, siga a mesma estrutura já usada para `Cliente` e `User`
- Prefira criar uma pasta dedicada em `Dtos`, um handler específico e interfaces focadas por agregado
- Preserve a ortografia atual dos nomes de projeto e namespaces já existentes, salvo refatoração explícita

## O que evitar

- acessar banco diretamente da camada `Catalogo`
- retornar entidade de domínio crua no endpoint
- colocar validação de regra de negócio dentro de `Program.cs`
- criar classes utilitárias genéricas sem papel arquitetural claro
- usar métodos estáticos para esconder dependências relevantes
- introduzir dependência circular entre projetos
- misturar código de teste com código de produção

## Testes esperados

Toda mudança relevante deve considerar:

- testes de unidade para regras de domínio e casos de uso
- testes de integração quando houver impacto em repositórios, autenticação ou pipeline HTTP
- cobertura mínima dos fluxos principais de cliente, produto e autenticação

## Estratégia de testes recomendada

- Testes de domínio:
  - invariantes das entidades
  - validações de entrada
  - regras centrais independentes de infraestrutura
- Testes de aplicação:
  - fluxos de cadastro, edição, busca e autenticação
  - cenários de sucesso e falha
  - comportamento dos handlers usando dependências mockadas
- Testes de infraestrutura:
  - contratos dos repositórios
  - geração e validação de token
  - hash e verificação de senha
- Testes de API:
  - status codes corretos
  - serialização dos contratos
  - comportamento básico dos endpoints críticos

## Padrão de evolução para a feature Produto

Quando a feature de produto for criada ou expandida:

1. Criar entidade e contratos de domínio específicos para produto
2. Criar DTOs de leitura e escrita em `Catalogo.Application/Dtos/Produto`
3. Implementar handler ou serviço de aplicação dedicado ao agregado produto
4. Criar repositório de produto na infraestrutura respeitando contrato interno
5. Expor endpoints próprios em controller separado
6. Adicionar testes cobrindo cadastro, edição, busca e remoção

## Checklist antes de concluir uma alteração

- A responsabilidade ficou na camada correta?
- A direção das dependências continua correta?
- O código novo respeita SOLID?
- Há duplicação evitável?
- O controller ficou fino?
- Os contratos foram mantidos coesos?
- Os nomes seguem o padrão do projeto?
- O tratamento de erro permaneceu consistente?
- O mapeamento entre entidade e DTO ficou fora do controller?
- A alteração está coberta por testes adequados?
- O projeto continua compilando e os testes passam?

## Comandos úteis

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project Catalogo/Catalogo.csproj
```

## Instrução final para agentes

Ao implementar mudanças, priorize clareza arquitetural sobre atalhos.
Se houver conflito entre velocidade e desenho limpo, escolha a solução que preserve a arquitetura do projeto e facilite manutenção futura.
