import { CommonModule } from '@angular/common';
import { Component, EventEmitter, inject, Output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import {
  OptimizationResponseDto,
  SENIORITY_OPTIONS,
  SeniorityLevel,
} from '../../../core/models/optimization.models';
import { OptimizerApiService } from '../../../core/services/optimizer-api.service';

export interface OptimizationCompletedEvent {
  result: OptimizationResponseDto;
  jobTitle: string;
  companyName?: string;
}

type InputMode = 'pdf' | 'text';

@Component({
  selector: 'app-optimization-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './optimization-form.component.html',
  styleUrl: './optimization-form.component.scss',
})
export class OptimizationFormComponent {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(OptimizerApiService);

  @Output() optimizationCompleted = new EventEmitter<OptimizationCompletedEvent>();

  readonly seniorityOptions = SENIORITY_OPTIONS;
  readonly mode = signal<InputMode>('pdf');
  readonly selectedFile = signal<File | null>(null);
  readonly isDragging = signal(false);
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    jobTitle: ['', [Validators.required, Validators.maxLength(200)]],
    companyName: ['', [Validators.maxLength(200)]],
    seniority: [SeniorityLevel.NotSpecified],
    location: ['', [Validators.maxLength(200)]],
    jobDescription: ['', [Validators.required, Validators.minLength(10)]],
    candidateName: ['', [Validators.maxLength(150)]],
    resumeRawText: [''],
  });

  setMode(newMode: InputMode): void {
    this.mode.set(newMode);
    this.errorMessage.set(null);
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.handleFile(file);
    input.value = '';
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragging.set(true);
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    this.isDragging.set(false);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging.set(false);
    const file = event.dataTransfer?.files?.[0] ?? null;
    this.handleFile(file);
  }

  removeFile(): void {
    this.selectedFile.set(null);
  }

  formatFileSize(bytes: number): string {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    return `${(bytes / (1024 * 1024)).toFixed(2)} MB`;
  }

  submit(): void {
    this.errorMessage.set(null);

    if (this.form.controls.jobTitle.invalid || this.form.controls.jobDescription.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage.set('Preencha o título e a descrição da vaga antes de continuar.');
      return;
    }

    const values = this.form.getRawValue();

    if (this.mode() === 'pdf') {
      const file = this.selectedFile();
      if (!file) {
        this.errorMessage.set('Selecione um arquivo PDF do seu currículo.');
        return;
      }

      this.isSubmitting.set(true);
      this.api
        .optimizeFromPdf({
          file,
          jobTitle: values.jobTitle.trim(),
          jobDescription: values.jobDescription.trim(),
          companyName: values.companyName.trim() || undefined,
          seniority: Number(values.seniority) as SeniorityLevel,
          location: values.location.trim() || undefined,
        })
        .pipe(finalize(() => this.isSubmitting.set(false)))
        .subscribe({
          next: (result) => {
            this.optimizationCompleted.emit({
              result,
              jobTitle: values.jobTitle.trim(),
              companyName: values.companyName.trim() || undefined,
            });
          },
          error: (err) => {
            this.errorMessage.set(this.extractErrorMessage(err));
          },
        });
      return;
    }

    if (!values.resumeRawText.trim()) {
      this.errorMessage.set('Cole o conteúdo do seu currículo no campo de texto.');
      return;
    }

    this.isSubmitting.set(true);
    this.api
      .optimizeFromText({
        jobTitle: values.jobTitle.trim(),
        jobDescription: values.jobDescription.trim(),
        companyName: values.companyName.trim() || undefined,
        seniority: Number(values.seniority) as SeniorityLevel,
        location: values.location.trim() || undefined,
        candidateName: values.candidateName.trim() || undefined,
        resumeRawText: values.resumeRawText.trim(),
      })
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: (result) => {
          this.optimizationCompleted.emit({
            result,
            jobTitle: values.jobTitle.trim(),
            companyName: values.companyName.trim() || undefined,
          });
        },
        error: (err) => {
          this.errorMessage.set(this.extractErrorMessage(err));
        },
      });
  }

  private handleFile(file: File | null): void {
    if (!file) return;
    if (!file.name.toLowerCase().endsWith('.pdf')) {
      this.errorMessage.set('O arquivo deve estar no formato .pdf.');
      return;
    }
    this.errorMessage.set(null);
    this.selectedFile.set(file);
  }

  private extractErrorMessage(err: unknown): string {
    const httpErr = err as { error?: { error?: string; title?: string }; message?: string; status?: number };
    if (httpErr?.error?.error) {
      return httpErr.error.error;
    }
    if (httpErr?.error?.title) {
      return httpErr.error.title;
    }
    if (httpErr?.status === 0) {
      return 'Não foi possível conectar com a API. Verifique se o backend está rodando.';
    }
    return httpErr?.message || 'Erro inesperado ao processar a otimização.';
  }
}
