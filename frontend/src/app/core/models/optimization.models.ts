export enum SeniorityLevel {
  NotSpecified = 0,
  Internship = 1,
  Junior = 2,
  MidLevel = 3,
  Senior = 4,
  Lead = 5,
  Specialist = 6,
  Manager = 7,
  Director = 8,
}

export enum OptimizationStatus {
  Pending = 0,
  PdfExtracted = 1,
  AnalyzingWithAi = 2,
  Completed = 3,
  Failed = 4,
}

export const SENIORITY_OPTIONS: ReadonlyArray<{ value: SeniorityLevel; label: string }> = [
  { value: SeniorityLevel.NotSpecified, label: 'Não especificado' },
  { value: SeniorityLevel.Internship, label: 'Estágio' },
  { value: SeniorityLevel.Junior, label: 'Júnior' },
  { value: SeniorityLevel.MidLevel, label: 'Pleno' },
  { value: SeniorityLevel.Senior, label: 'Sênior' },
  { value: SeniorityLevel.Lead, label: 'Lead / Tech Lead' },
  { value: SeniorityLevel.Specialist, label: 'Especialista' },
  { value: SeniorityLevel.Manager, label: 'Gerente' },
  { value: SeniorityLevel.Director, label: 'Diretor' },
];

export const STATUS_LABELS: Record<OptimizationStatus, string> = {
  [OptimizationStatus.Pending]: 'Pendente',
  [OptimizationStatus.PdfExtracted]: 'PDF Extraído',
  [OptimizationStatus.AnalyzingWithAi]: 'Analisando com IA',
  [OptimizationStatus.Completed]: 'Concluída',
  [OptimizationStatus.Failed]: 'Falhou',
};

export interface MatchScoreDto {
  overallScore: number;
  skillsScore: number;
  experienceScore: number;
  keywordsScore: number;
}

export interface AnalysisFeedbackDto {
  keyStrengths: string[];
  missingSkills: string[];
  missingKeywords: string[];
  improvementSuggestions: string[];
  atsOptimizationNotes: string | null;
}

export interface WorkExperienceDto {
  companyName: string;
  position: string;
  description: string;
  location: string | null;
  startDate: string | null;
  endDate: string | null;
  isCurrentRole: boolean;
  keyAchievements: string[];
  technologiesUsed: string[];
}

export interface SkillDto {
  name: string;
  category: string;
  level: string | null;
}

export interface OptimizationResponseDto {
  sessionId: string;
  resumeId: string;
  JobPositionId?: string;
  jobPositionId: string;
  status: OptimizationStatus;
  score: MatchScoreDto | null;
  feedback: AnalysisFeedbackDto | null;
  optimizedSummary: string | null;
  optimizedExperiences: WorkExperienceDto[];
  optimizedSkills: SkillDto[];
  optimizedMarkdownContent: string | null;
  optimizedPdfPath: string | null;
  errorMessage: string | null;
  createdAt: string;
  completedAt: string | null;
}

export interface OptimizeResumeFromTextRequest {
  jobTitle: string;
  jobDescription: string;
  companyName?: string;
  seniority: SeniorityLevel;
  location?: string;
  resumeRawText: string;
  candidateName?: string;
}

export interface OptimizePdfPayload {
  file: File;
  jobTitle: string;
  jobDescription: string;
  companyName?: string;
  seniority: SeniorityLevel;
  location?: string;
}

export interface RecentSessionItem {
  sessionId: string;
  jobTitle: string;
  companyName?: string;
  overallScore?: number | null;
  createdAt: string;
}
