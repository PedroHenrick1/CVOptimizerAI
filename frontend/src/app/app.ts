import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { OptimizationResponseDto, RecentSessionItem } from './core/models/optimization.models';
import { OptimizerApiService } from './core/services/optimizer-api.service';
import { RecentSessionsService } from './core/services/recent-sessions.service';
import {
  OptimizationCompletedEvent,
  OptimizationFormComponent,
} from './features/optimizer/optimization-form/optimization-form.component';
import { OptimizationResultComponent } from './features/optimizer/optimization-result/optimization-result.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, OptimizationFormComponent, OptimizationResultComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App implements OnInit {
  private readonly api = inject(OptimizerApiService);
  readonly recentSessions = inject(RecentSessionsService);

  readonly currentResult = signal<OptimizationResponseDto | null>(null);
  readonly apiHealthy = signal<boolean | null>(null);
  readonly loadingSession = signal(false);
  readonly sessionError = signal<string | null>(null);

  ngOnInit(): void {
    this.refreshHealth();
  }

  refreshHealth(): void {
    this.api.checkHealth().subscribe({
      next: (res) => this.apiHealthy.set(res.status === 'healthy'),
      error: () => this.apiHealthy.set(false),
    });
  }

  onOptimizationCompleted(event: OptimizationCompletedEvent): void {
    this.sessionError.set(null);
    this.currentResult.set(event.result);
    this.recentSessions.add({
      sessionId: event.result.sessionId,
      jobTitle: event.jobTitle,
      companyName: event.companyName,
      overallScore: event.result.score?.overallScore ?? null,
      createdAt: event.result.createdAt,
    });
  }

  openSession(item: RecentSessionItem): void {
    this.sessionError.set(null);
    this.loadingSession.set(true);
    this.api
      .getSessionById(item.sessionId)
      .pipe(finalize(() => this.loadingSession.set(false)))
      .subscribe({
        next: (result) => this.currentResult.set(result),
        error: () =>
          this.sessionError.set('Não foi possível carregar a sessão selecionada do banco de dados.'),
      });
  }

  startNew(): void {
    this.sessionError.set(null);
    this.currentResult.set(null);
  }
}
