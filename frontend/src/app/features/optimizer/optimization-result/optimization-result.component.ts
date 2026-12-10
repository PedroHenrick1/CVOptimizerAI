import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnDestroy,
  Output,
  SimpleChanges,
  inject,
  signal,
} from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Subscription } from 'rxjs';
import {
  OptimizationResponseDto,
  STATUS_LABELS,
} from '../../../core/models/optimization.models';
import { OptimizerApiService } from '../../../core/services/optimizer-api.service';

type ResultTab = 'pdf' | 'structured' | 'markdown';

@Component({
  selector: 'app-optimization-result',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './optimization-result.component.html',
  styleUrl: './optimization-result.component.scss',
})
export class OptimizationResultComponent implements OnChanges, OnDestroy {
  @Input({ required: true }) result!: OptimizationResponseDto;
  @Output() resetRequested = new EventEmitter<void>();

  private readonly api = inject(OptimizerApiService);
  private readonly sanitizer = inject(DomSanitizer);

  readonly activeTab = signal<ResultTab>('pdf');
  readonly copied = signal(false);
  readonly statusLabels = STATUS_LABELS;

  readonly pdfLoading = signal(false);
  readonly pdfError = signal<string | null>(null);
  readonly pdfPreviewUrl = signal<SafeResourceUrl | null>(null);
  readonly downloadingPdf = signal(false);

  private pdfBlob: Blob | null = null;
  private rawObjectUrl: string | null = null;
  private pdfSub: Subscription | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['result'] && this.result?.sessionId) {
      this.loadPdfPreview();
    }
  }

  ngOnDestroy(): void {
    this.pdfSub?.unsubscribe();
    this.revokePreviewUrl();
  }

  setTab(tab: ResultTab): void {
    this.activeTab.set(tab);
  }

  scoreTier(score: number): 'high' | 'medium' | 'low' {
    if (score >= 75) return 'high';
    if (score >= 50) return 'medium';
    return 'low';
  }

  retryPdf(): void {
    if (this.result?.sessionId) {
      this.loadPdfPreview();
    }
  }

  downloadPdf(): void {
    if (!this.result?.sessionId) return;

    if (this.pdfBlob) {
      this.triggerPdfDownload(this.pdfBlob);
      return;
    }

    this.downloadingPdf.set(true);
    this.api.getSessionPdf(this.result.sessionId, true).subscribe({
      next: (blob) => {
        this.pdfBlob = blob;
        this.downloadingPdf.set(false);
        this.triggerPdfDownload(blob);
      },
      error: () => {
        this.downloadingPdf.set(false);
        this.pdfError.set('Não foi possível baixar o currículo em PDF. Tente novamente.');
      },
    });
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

  private loadPdfPreview(): void {
    this.pdfSub?.unsubscribe();
    this.revokePreviewUrl();
    this.pdfBlob = null;
    this.pdfError.set(null);
    this.pdfLoading.set(true);

    this.pdfSub = this.api.getSessionPdf(this.result.sessionId, false).subscribe({
      next: (blob) => {
        this.pdfBlob = blob;
        this.rawObjectUrl = URL.createObjectURL(blob);
        this.pdfPreviewUrl.set(this.sanitizer.bypassSecurityTrustResourceUrl(this.rawObjectUrl));
        this.pdfLoading.set(false);
      },
      error: () => {
        this.pdfError.set('Não foi possível gerar a visualização do PDF desta sessão.');
        this.pdfLoading.set(false);
      },
    });
  }

  private triggerPdfDownload(blob: Blob): void {
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `curriculo-otimizado-${this.result.sessionId.slice(0, 8)}.pdf`;
    link.click();
    URL.revokeObjectURL(url);
  }

  private revokePreviewUrl(): void {
    if (this.rawObjectUrl) {
      URL.revokeObjectURL(this.rawObjectUrl);
      this.rawObjectUrl = null;
    }
    this.pdfPreviewUrl.set(null);
  }
}
