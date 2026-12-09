import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output, signal } from '@angular/core';
import {
  OptimizationResponseDto,
  STATUS_LABELS,
} from '../../../core/models/optimization.models';

type ResultTab = 'structured' | 'markdown';

@Component({
  selector: 'app-optimization-result',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './optimization-result.component.html',
  styleUrl: './optimization-result.component.scss',
})
export class OptimizationResultComponent {
  @Input({ required: true }) result!: OptimizationResponseDto;
  @Output() resetRequested = new EventEmitter<void>();

  readonly activeTab = signal<ResultTab>('structured');
  readonly copied = signal(false);
  readonly statusLabels = STATUS_LABELS;

  setTab(tab: ResultTab): void {
    this.activeTab.set(tab);
  }

  scoreTier(score: number): 'high' | 'medium' | 'low' {
    if (score >= 75) return 'high';
    if (score >= 50) return 'medium';
    return 'low';
  }

  async copyMarkdown(): Promise<void> {
    const content = this.result.optimizedMarkdownContent;
    if (!content) return;

    try {
      await navigator.clipboard.writeText(content);
      this.copied.set(true);
      setTimeout(() => this.copied.set(false), 2000);
    } catch {
      // Fallback for non-HTTPS contexts
      const textarea = document.createElement('textarea');
      textarea.value = content;
      document.body.appendChild(textarea);
      textarea.select();
      document.execCommand('copy');
      document.body.removeChild(textarea);
      this.copied.set(true);
      setTimeout(() => this.copied.set(false), 2000);
    }
  }

  downloadMarkdown(): void {
    const content = this.result.optimizedMarkdownContent;
    if (!content) return;

    const blob = new Blob([content], { type: 'text/markdown;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `curriculo-otimizado-${this.result.sessionId.slice(0, 8)}.md`;
    link.click();
    URL.revokeObjectURL(url);
  }
}
