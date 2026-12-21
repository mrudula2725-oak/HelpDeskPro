import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Api } from '../../../core/services/api';

interface DashboardSummary {
  totalTickets: number;
  openTickets: number;
  assignedTickets: number;
  inProgressTickets: number;
  resolvedTickets: number;
  closedTickets: number;
  unreadNotifications: number;
}

interface Ticket {
  id: number;
  title: string;
  description: string;
  status: string;
  priorityId: number;
  categoryId: number;
  createdAt: string;
  assignedAt: string | null;
}

@Component({
  selector: 'app-agent-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {

  summary: DashboardSummary | null = null;
  tickets: Ticket[] = [];

  loading = true;
  errorMessage = '';

  constructor(private api: Api) { }

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.get<DashboardSummary>('dashboard/agent')
      .subscribe({
        next: (data) => {
          this.summary = data;
          this.loading = false;
        },
        error: (error) => {
          console.error('Dashboard error:', error);
          this.errorMessage = 'Unable to load dashboard summary.';
          this.loading = false;
        }
      });

    this.api.get<Ticket[]>('tickets')
      .subscribe({
        next: (data) => {
          this.tickets = data;
        },
        error: (error) => {
          console.error('Tickets error:', error);
          this.errorMessage = 'Unable to load assigned tickets.';
        }
      });
  }

  retry(): void {
    this.loadDashboard();
  }
}
