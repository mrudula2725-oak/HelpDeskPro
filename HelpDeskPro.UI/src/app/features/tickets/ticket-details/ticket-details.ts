
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import { Api } from '../../../core/services/api';
import { TicketComments } from '../ticket-comments/ticket-comments';
import { TicketAttachments } from '../ticket-attachments/ticket-attachments';

interface TicketDetailsData {
  id: number;
  title: string;
  description: string;
  createdBy: number;
  assignedTo: number | null;
  categoryId: number;
  priorityId: number;
  status: string;
  resolutionNotes: string | null;
  createdAt: string;
  updatedAt?: string;
  assignedAt?: string | null;
  resolvedAt?: string | null;
  closedAt?: string | null;
}

@Component({
  selector: 'app-ticket-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    TicketComments,

    TicketAttachments
  ],
  templateUrl: './ticket-details.html',
  styleUrl: './ticket-details.css'
})
export class TicketDetails implements OnInit {

  ticketId = 0;

  ticket: TicketDetailsData | null = null;

  loading = true;
  errorMessage = '';

  constructor(
    private api: Api,
    private route: ActivatedRoute,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.ticketId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!Number.isInteger(this.ticketId) || this.ticketId <= 0) {
      this.errorMessage = 'Invalid ticket ID.';
      this.loading = false;
      this.cdr.detectChanges();
      return;
    }

    this.loadTicketDetails();
  }

  loadTicketDetails(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.get<TicketDetailsData>(
      `tickets/${this.ticketId}`
    ).subscribe({
      next: (response: TicketDetailsData) => {

        console.log('TICKET DETAILS RESPONSE:', response);

        this.ticket = response;
        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {

        console.error('Ticket details API error:', error);

        this.errorMessage = 'Unable to load ticket details.';
        this.loading = false;

        this.cdr.detectChanges();
      }
    });
  }

  viewHistory(): void {
    this.router.navigate([
      '/tickets',
      this.ticketId,
      'history'
    ]);
  }
}
