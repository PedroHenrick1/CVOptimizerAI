import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  OptimizationResponseDto,
  OptimizePdfPayload,
  OptimizeResumeFromTextRequest,
} from '../models/optimization.models';

export interface HealthStatus {
  status: string;
  database: string;
}

@Injectable({
  providedIn: 'root',
})
export class OptimizerApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/optimizer';

  optimizeFromPdf(payload: OptimizePdfPayload): Observable<OptimizationResponseDto> {
    const formData = new FormData();
    formData.append('File', payload.file);
    formData.append('JobTitle', payload.jobTitle);
    formData.append('JobDescription', payload.jobDescription);
    formData.append('Seniority', String(payload.seniority));

    if (payload.companyName?.trim()) {
      formData.append('CompanyName', payload.companyName.trim());
    }
    if (payload.location?.trim()) {
      formData.append('Location', payload.location.trim());
    }

    return this.http.post<OptimizationResponseDto>(`${this.baseUrl}/optimize-pdf`, formData);
  }

  optimizeFromText(payload: OptimizeResumeFromTextRequest): Observable<OptimizationResponseDto> {
    return this.http.post<OptimizationResponseDto>(`${this.baseUrl}/optimize-text`, payload);
  }

  getSessionById(id: string): Observable<OptimizationResponseDto> {
    return this.http.get<OptimizationResponseDto>(`${this.baseUrl}/sessions/${encodeURIComponent(id)}`);
  }

  getSessionPdf(id: string, download = false): Observable<Blob> {
    const query = download ? '?download=true' : '';
    return this.http.get(`${this.baseUrl}/sessions/${encodeURIComponent(id)}/pdf${query}`, {
      responseType: 'blob',
    });
  }

  checkHealth(): Observable<HealthStatus> {
    return this.http.get<HealthStatus>('/health');
  }
}
