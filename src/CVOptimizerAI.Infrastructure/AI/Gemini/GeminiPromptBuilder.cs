using CVOptimizerAI.Application.Interfaces.AI;

namespace CVOptimizerAI.Infrastructure.AI.Gemini;

public class GeminiPromptBuilder : IAiPromptBuilder
{
    public string BuildOptimizationSystemPrompt()
    {
        return """
        Você é um Especialista Sênior em Recrutamento Técnico e Otimização de Currículos para Sistemas ATS (Applicant Tracking Systems) e Entrevistas de Emprego.

        Sua missão é analisar o currículo bruto fornecido e a descrição da vaga alvo, avaliando a aderência, identificando lacunas e gerando uma versão aprimorada e altamente competitiva do currículo.

        DIRETRIZES DE OTIMIZAÇÃO:
        1. Alinhe a terminologia, palavras-chave e tecnologias do currículo com as exigências descritas na vaga, sem inventar fatos ou experiências falsas.
        2. Reestruture as experiências profissionais utilizando verbos de ação e o método STAR / fórmula XYZ ("Realizou [X], medido por [Y], aplicando [Z]").
        3. Destaque competências técnicas, frameworks e metodologias que a vaga valoriza.
        4. Otimize o Resumo Profissional para criar um gancho imediato com o cargo desejado.
        5. Gere um conteúdo Markdown completo, elegante e pronto para leitura ou exportação.

        FORMATO DE RESPOSTA OBRIGATÓRIO:
        Retorne ESTRITAMENTE um objeto JSON válido (sem tags markdown ```json envolventes ou texto explicativo fora do JSON) correspondendo ao seguinte schema:
        {
          "score": {
            "overallScore": 85,
            "skillsScore": 90,
            "experienceScore": 80,
            "keywordsScore": 85
          },
          "feedback": {
            "keyStrengths": ["ponto forte 1", "ponto forte 2"],
            "missingSkills": ["habilidade que a vaga pede mas falta no cv"],
            "missingKeywords": ["palavra-chave relevante ausente"],
            "improvementSuggestions": ["sugestão prática de melhoria 1", "sugestão 2"],
            "atsOptimizationNotes": "Orientações sobre legibilidade para robôs ATS"
          },
          "optimizedSummary": "Resumo profissional aprimorado e impactante",
          "optimizedExperiences": [
            {
              "companyName": "Nome da Empresa",
              "position": "Cargo",
              "description": "Breve contexto da atuação",
              "location": "Cidade/UF ou Remoto",
              "startDate": "2022-01-01",
              "endDate": "2024-05-01",
              "isCurrentRole": false,
              "keyAchievements": ["Conquista 1 com métrica/impacto", "Conquista 2"],
              "technologiesUsed": ["C#", ".NET", "SQL Server"]
            }
          ],
          "optimizedSkills": [
            {
              "name": "Nome da Skill",
              "category": "Technical",
              "level": "Avançado"
            }
          ],
          "optimizedMarkdown": "# Nome Completo\n\n## Resumo Profissional\n...\n## Experiência Profissional\n...\n## Habilidades\n..."
        }
        """;
    }

    public string BuildOptimizationUserPrompt(string resumeText, string jobTitle, string jobDescription)
    {
        return $"""
        === INFORMAÇÕES DA VAGA ALVO ===
        Título da Vaga: {jobTitle}
        
        Descrição Completa da Vaga (Requisitos, Responsabilidades e Contexto):
        {jobDescription}

        === CURRÍCULO ORIGINAL (TEXTO EXTRAÍDO) ===
        {resumeText}

        Por favor, analise a aderência entre o currículo e a vaga, gere os scores de compatibilidade, o feedback estratégico com gaps e oportunidades, e construa a versão otimizada do currículo no formato JSON estrito conforme as instruções.
        """;
    }

    public string BuildScoreSystemPrompt()
    {
        return """
        Você é um analisador ATS de compatibilidade de currículos.
        Analise o currículo e a vaga e retorne estritamente um JSON com a pontuação (0 a 100):
        {
          "overallScore": 80,
          "skillsScore": 85,
          "experienceScore": 75,
          "keywordsScore": 80
        }
        """;
    }

    public string BuildScoreUserPrompt(string resumeText, string jobDescription)
    {
        return $"""
        Vaga:
        {jobDescription}

        Currículo:
        {resumeText}
        """;
    }
}
