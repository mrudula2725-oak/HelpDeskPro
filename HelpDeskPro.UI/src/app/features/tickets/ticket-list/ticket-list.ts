
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { Api } from '../../../core/services/api';

interface Ticket {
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
  selector: 'app-ticket-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    FormsModule
  ],
  templateUrl: './ticket-list.html',
  styleUrl: './ticket-list.css'
})
export class TicketList implements OnInit {

  tickets: Ticket[] = [];

  loading = true;
  errorMessage = '';

  searchText = '';
  selectedStatus = 'All';

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadTickets();
  }

  loadTickets(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.get<Ticket[]>('tickets').subscribe({

      next: (response: Ticket[]) => {
        console.log('ALL TICKETS RESPONSE:', response);

        this.tickets = [...response].sort(
          (a, b) =>
            new Date(b.createdAt).getTime() -
            new Date(a.createdAt).getTime()
        );

        this.loading = false;

        console.log('TICKETS LOADED:', this.tickets.length);

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {
        console.error('All tickets API error:', error);

        this.errorMessage = 'Unable to load tickets.';
        this.loading = false;

        this.cdr.detectChanges();
      }

    });
  }

  get filteredTickets(): Ticket[] {

    return this.tickets.filter((ticket: Ticket) => {

      const search = this.searchText.toLowerCase().trim();

      const matchesSearch =
        ticket.title.toLowerCase().includes(search) ||
        ticket.description.toLowerCase().includes(search) ||
        ticket.id.toString().includes(search);

      const matchesStatus =
        this.selectedStatus === 'All' ||
        ticket.status === this.selectedStatus;

      return matchesSearch && matchesStatus;

    });
  }

  countByStatus(status: string): number {

    return this.tickets.filter(
      (ticket: Ticket) => ticket.status === status
    ).length;

  }

}
