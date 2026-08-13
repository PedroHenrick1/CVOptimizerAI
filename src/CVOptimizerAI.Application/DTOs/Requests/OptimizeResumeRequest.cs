using CVOptimizerAI.Domain.Enums;

namespace CVOptimizerAI.Application.DTOs.Requests;

public class OptimizeResumeRequest
{
    public string JobTitle { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public SeniorityLevel Seniority { get; set; } = SeniorityLevel.NotSpecified;
    public string? Location { get; set; }

    public string FileName { get; set; } = string.Empty;
    public Stream? PdfStream { get; set; }
}

public class OptimizeResumeFromTextRequest
{
    public string JobTitle { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public SeniorityLevel Seniority { get; set; } = SeniorityLevel.NotSpecified;
    public string? Location { get; set; }

    public string ResumeRawText { get; set; } = string.Empty;
    public string? CandidateName { get; set; }
}
