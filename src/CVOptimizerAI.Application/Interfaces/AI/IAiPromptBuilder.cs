namespace CVOptimizerAI.Application.Interfaces.AI;

public interface IAiPromptBuilder
{
    string BuildOptimizationSystemPrompt();
    string BuildOptimizationUserPrompt(string resumeText, string jobTitle, string jobDescription);
    string BuildScoreSystemPrompt();
    string BuildScoreUserPrompt(string resumeText, string jobDescription);
}
