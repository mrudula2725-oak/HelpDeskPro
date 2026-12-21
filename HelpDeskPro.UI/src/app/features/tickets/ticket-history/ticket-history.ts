
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';

import { Api } from '../../../core/services/api';

interface TicketHistoryItem {
  id: number;
  ticketId: number;
  changedBy: number;
  oldStatus: string;
  newStatus: string;
  changeNote: string;
  changedAt: string;
}

interface TicketHistoryResponse {
  ticketId: number;
  totalChanges: number;
  history: TicketHistoryItem[];
}

@Component({
  selector: 'app-ticket-history',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './ticket-history.html',
  styleUrl: './ticket-history.css'
})
export class TicketHistory implements OnInit {

  ticketId = 0;

  historyData: TicketHistoryResponse | null = null;

  loading = true;
  errorMessage = '';

  constructor(
    private api: Api,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {

    const routeId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!Number.isInteger(routeId) || routeId <= 0) {
      this.errorMessage = 'Invalid ticket ID.';
      this.loading = false;
      this.cdr.detectChanges();
      return;
    }

    this.ticketId = routeId;

    this.loadTicketHistory();
  }

  loadTicketHistory(): void {

    this.loading = true;
    this.errorMessage = '';
    this.historyData = null;

    this.api.get<TicketHistoryResponse>(
      `tickets/${this.ticketId}/history`
    ).subscribe({

      next: (response: TicketHistoryResponse) => {

        console.log('TICKET HISTORY RESPONSE:', response);

        this.historyData = response;
        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {

        console.error('Ticket history API error:', error);

        this.errorMessage = 'Unable to load ticket history.';

        this.loading = false;

        this.cdr.detectChanges();
      }

    });
  }
}
