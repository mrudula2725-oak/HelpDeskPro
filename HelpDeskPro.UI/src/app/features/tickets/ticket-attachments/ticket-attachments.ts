
import {
  Component,
  Input,
  OnInit,
  OnChanges,
  SimpleChanges,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Api } from '../../../core/services/api';

@Component({
  selector: 'app-ticket-attachments',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ticket-attachments.html',
  styleUrl: './ticket-attachments.css'
})
export class TicketAttachments implements OnInit, OnChanges {

  @Input() ticketId!: number;

  private http = inject(HttpClient);

  attachments: any[] = [];
  loading = false;
  errorMessage = '';
  uploading = false;
  selectedFile: File | null = null;
  successMessage = '';

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadAttachments();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['ticketId'] && !changes['ticketId'].firstChange) {
      this.loadAttachments();
    }
  }

  // Load ticket attachments
  loadAttachments(): void {
    if (!this.ticketId) return;

    this.loading = true;
    this.errorMessage = '';

    this.api.get<any>(
      `ticket-attachments/${this.ticketId}`
    ).subscribe({
      next: (response) => {
        this.attachments = response.attachments || [];
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to load attachments.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Select file
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.selectedFile = input.files?.[0] || null;
    this.successMessage = '';
    this.errorMessage = '';
  }

  // Upload file
  uploadFile(): void {
    if (!this.selectedFile || this.uploading) return;

    const formData = new FormData();
    formData.append('File', this.selectedFile);

    this.uploading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.api.post<any>(
      `ticket-attachments/${this.ticketId}/upload`,
      formData
    ).subscribe({
      next: (response) => {
        this.successMessage =
          response.message || 'File uploaded successfully.';

        this.selectedFile = null;
        this.uploading = false;

        this.loadAttachments();
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'File upload failed.';

        this.uploading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Download attachment
  downloadAttachment(attachmentId: number): void {

    const token = localStorage.getItem('helpdesk_token');

    if (!token) {
      this.errorMessage = 'Please login again to download this file.';
      return;
    }

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.http.get(
      `https://localhost:7018/api/ticket-attachments/download/${attachmentId}`,
      {
        headers: headers,
        responseType: 'blob'
      }
    ).subscribe({
      next: (blob: Blob) => {

        const url = window.URL.createObjectURL(blob);

        const link = document.createElement('a');
        link.href = url;

        const attachment = this.attachments.find(
          item => item.id === attachmentId
        );

        link.download = attachment?.fileName || 'attachment';

        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);

        window.URL.revokeObjectURL(url);
      },
      error: () => {
        this.errorMessage = 'Unable to download attachment.';
        this.cdr.detectChanges();
      }
    });
  }
}
