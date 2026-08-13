# 📄 CVOptimizerAI

> **Otimizador Inteligente de Currículos com Inteligência Artificial (Google Gemini)**

O **CVOptimizerAI** é uma solução desenvolvida em **.NET 8** com arquitetura baseada em **Domain-Driven Design (DDD)** e **Clean Architecture**. O sistema recebe um currículo em formato PDF e a descrição da vaga desejada, realiza uma análise aprofundada de compatibilidade e lacunas técnicas utilizando a API do **Google Gemini**, e gera um currículo otimizado sob medida para maximizar as chances do candidato em sistemas ATS (Applicant Tracking Systems) e processos seletivos.

---

## 🎯 Funcionalidades Principais

- **Upload e Extração de PDF**: Leitura e parsing estruturado do conteúdo textual de currículos enviados em formato PDF.
- **Análise Semântica de Compatibilidade**: Comparação entre o perfil do candidato e os requisitos da vaga (hard skills, soft skills, tempo de experiência e palavras-chave).
- **Otimização via Google Gemini AI**: Reestruturação de tópicos, enriquecimento de descrições de experiências e destaque estratégico de competências alinhadas à vaga.
- **Geração de Novo Currículo Otimizado**: Exportação do currículo aprimorado e relatório com insights e score de compatibilidade.

---

## 🏛️ Arquitetura e Estrutura DDD

O projeto segue os princípios de **Domain-Driven Design (DDD)** e **Clean Architecture**, garantindo baixo acoplamento, alta coesão e facilidade para testes:

```text
CVOptimizerAI/
├── src/
│   ├── CVOptimizerAI.Domain/           # Camada de Domínio (Regras de negócio puras)
│   │   ├── Entities/                   # Entidades (ex: Resume, JobPosition, OptimizationAnalysis)
│   │   ├── ValueObjects/               # Objetos de Valor (ex: SkillMatch, ContactInfo, Score)
│   │   ├── Interfaces/                 # Contratos de repositórios e serviços de domínio
│   │   └── Exceptions/                 # Exceções de domínio
│   │
│   ├── CVOptimizerAI.Application/      # Camada de Aplicação (Casos de uso e orquestração)
│   │   ├── UseCases/                   # Use Cases (ex: OptimizeResumeUseCase, ExtractResumeUseCase)
│   │   ├── DTOs/                       # Data Transfer Objects (Requests e Responses)
│   │   └── Interfaces/                 # Contratos dos serviços da aplicação
│   │
│   ├── CVOptimizerAI.Infrastructure/   # Camada de Infraestrutura (Tecnologias externas)
│   │   ├── AI/Gemini/                  # Integração com Google Gemini API e engenharia de prompts
│   │   ├── Pdf/                        # Serviços de extração e geração de arquivos PDF
│   │   └── Persistence/                # Banco de dados, mapeamentos e repositórios
│   │
│   └── CVOptimizerAI.API/              # Camada de Apresentação (Web API .NET 8)
│       ├── Controllers/                # Endpoints REST (Upload, Otimização, Download)
│       ├── Middlewares/                # Tratamento global de erros e logging
│       └── Configurations/             # Injeção de dependências e Swagger
```

---

## 🛠️ Tecnologias Utilizadas

- **Linguagem & Framework**: [.NET 8](https://dotnet.microsoft.com/) / C# 12
- **IA Generativa**: [Google Gemini API](https://ai.google.dev/)
- **Documentação da API**: Swagger / OpenAPI
- **Manipulação de PDF**: Bibliotecas de extração e formatação de texto em PDF
- **Padrões de Projeto**: DDD, Clean Architecture, Dependency Injection, Result Pattern

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado
- Chave de API do **Google Gemini** ([Google AI Studio](https://aistudio.google.com/))

### 1. Clonar o repositório
```bash
git clone https://github.com/seu-usuario/CVOptimizerAI.git
cd CVOptimizerAI
```

### 2. Configurar a Chave da API do Gemini
Configure sua chave no arquivo `appsettings.json` ou via variáveis de ambiente:

```json
{
  "GeminiSettings": {
    "ApiKey": "SUA_CHAVE_GEMINI_AQUI",
    "Model": "gemini-1.5-pro"
  }
}
```

### 3. Restaurar dependências e executar
```bash
dotnet restore
dotnet run --project src/CVOptimizerAI.API
```

Acesse o Swagger em: `https://localhost:7000/swagger` (ou porta configurada).

---

## 🗺️ Roadmap de Desenvolvimento

- [x] Criação da documentação inicial e `.gitignore`
- [ ] Modelagem do Domínio (Entidades, Value Objects e Regras de Negócio)
- [ ] Implementação do serviço de extração de texto de PDF
- [ ] Integração com a API do Google Gemini (Engenharia de prompts para otimização ATS)
- [ ] Criação dos Casos de Uso (Application Layer)
- [ ] Endpoints da API para upload, processamento e download
- [ ] Geração do PDF final reestruturado
- [ ] Criação do Frontend (Interface amigável para envio e visualização)

---

## 📄 Licença

Este projeto está sob a licença [MIT](LICENSE).
