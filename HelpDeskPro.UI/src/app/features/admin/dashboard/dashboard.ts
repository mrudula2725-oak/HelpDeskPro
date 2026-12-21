
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { BaseChartDirective } from 'ng2-charts';

import {
  NgIcon,
  provideIcons
} from '@ng-icons/core';

import {
  lucideLayoutDashboard,
  lucideUsers,
  lucideTicket,
  lucideTags,
  lucideChartPie,
  lucideBell,
  lucideSettings,
  lucideLogOut,
  lucideCircleCheck
} from '@ng-icons/lucide';

import {
  Chart,
  ChartConfiguration,
  ChartData,
  DoughnutController,
  ArcElement,
  Tooltip,
  Legend
} from 'chart.js';

import { Api } from '../../../core/services/api';

Chart.register(
  DoughnutController,
  ArcElement,
  Tooltip,
  Legend
);

// Dashboard summary response
interface AdminDashboardSummary {
  totalTickets: number;
  openTickets: number;
  assignedTickets: number;
  inProgressTickets: number;
  resolvedTickets: number;
  closedTickets: number;
  totalUsers: number;
  totalAgents: number;
  totalEmployees: number;
  unassignedTickets: number;
  unreadNotifications: number;
}

// Ticket status chart response
interface TicketStatus {
  status: string;
  totalTickets: number;
}

// Ticket priority chart response
interface TicketPriority {
  priorityName: string;
  totalTickets: number;
}

// Recent tickets response
interface RecentTicket {
  id: number;
  title: string;
  description: string;
  createdBy: number;
  assignedTo: number | null;
  categoryId: number;
  priorityId: number;
  status: string;
  createdAt: string;
}

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,

  imports: [
    CommonModule,
    BaseChartDirective,
    NgIcon
  ],

  providers: [
    provideIcons({
      lucideLayoutDashboard,
      lucideUsers,
      lucideTicket,
      lucideTags,
      lucideChartPie,
      lucideBell,
      lucideSettings,
      lucideLogOut,
      lucideCircleCheck
    })
  ],

  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {

  // Dashboard summary
  summary: AdminDashboardSummary | null = null;

  loading = true;
  errorMessage = '';

  // Ticket status chart
  statusLoading = true;
  statusError = '';

  doughnutChartType = 'doughnut' as const;

  doughnutChartData: ChartData<'doughnut'> = {
    labels: [],
    datasets: [
      {
        data: [],
        backgroundColor: [
          '#2563eb',
          '#f59e0b',
          '#8b5cf6',
          '#10b981',
          '#64748b'
        ],
        borderWidth: 2,
        borderColor: '#ffffff'
      }
    ]
  };

  doughnutChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom'
      }
    }
  };

  // Ticket priority chart
  priorityLoading = true;
  priorityError = '';

  priorityChartType = 'doughnut' as const;

  priorityChartData: ChartData<'doughnut'> = {
    labels: [],
    datasets: [
      {
        data: [],
        backgroundColor: [
          '#10b981',
          '#3b82f6',
          '#f59e0b',
          '#ef4444'
        ],
        borderWidth: 2,
        borderColor: '#ffffff'
      }
    ]
  };

  priorityChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom'
      }
    }
  };

  // Recent tickets
  recentTickets: RecentTicket[] = [];

  ticketsLoading = true;
  ticketsError = '';

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadDashboard();
    this.loadTicketStatus();
    this.loadTicketPriority();
    this.loadRecentTickets();
  }

  // Load dashboard summary
  loadDashboard(): void {

    this.loading = true;
    this.errorMessage = '';

    this.api.get<AdminDashboardSummary>(
      'dashboard/admin'
    ).subscribe({

      next: (response: AdminDashboardSummary) => {

        console.log('ADMIN DASHBOARD RESPONSE:', response);

        this.summary = response;
        this.loading = false;

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {

        console.error('Admin dashboard API error:', error);

        this.errorMessage = 'Unable to load dashboard data.';
        this.loading = false;

        this.cdr.detectChanges();
      }

    });
  }

  // Load ticket status chart
  loadTicketStatus(): void {

    this.statusLoading = true;
    this.statusError = '';

    this.api.get<TicketStatus[]>(
      'dashboard/charts/status'
    ).subscribe({

      next: (response: TicketStatus[]) => {

        console.log('TICKET STATUS RESPONSE:', response);

        this.doughnutChartData = {
          labels: response.map(item => item.status),
          datasets: [
            {
              data: response.map(item => item.totalTickets),
              backgroundColor: [
                '#2563eb',
                '#f59e0b',
                '#8b5cf6',
                '#10b981',
                '#64748b'
              ],
              borderWidth: 2,
              borderColor: '#ffffff'
            }
          ]
        };

        this.statusLoading = false;

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {

        console.error('Ticket status API error:', error);

        this.statusError = 'Unable to load ticket status.';
        this.statusLoading = false;

        this.cdr.detectChanges();
      }

    });
  }

  // Load ticket priority chart
  loadTicketPriority(): void {

    this.priorityLoading = true;
    this.priorityError = '';

    this.api.get<TicketPriority[]>(
      'dashboard/charts/priority'
    ).subscribe({

      next: (response: TicketPriority[]) => {

        console.log('TICKET PRIORITY RESPONSE:', response);

        this.priorityChartData = {
          labels: response.map(item => item.priorityName),
          datasets: [
            {
              data: response.map(item => item.totalTickets),
              backgroundColor: [
                '#10b981',
                '#3b82f6',
                '#f59e0b',
                '#ef4444'
              ],
              borderWidth: 2,
              borderColor: '#ffffff'
            }
          ]
        };

        this.priorityLoading = false;

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {

        console.error('Ticket priority API error:', error);

        this.priorityError = 'Unable to load ticket priority.';
        this.priorityLoading = false;

        this.cdr.detectChanges();
      }

    });
  }

  // Load recent tickets
  loadRecentTickets(): void {

    this.ticketsLoading = true;
    this.ticketsError = '';

    this.api.get<RecentTicket[]>(
      'tickets'
    ).subscribe({

      next: (response: RecentTicket[]) => {

        console.log('RECENT TICKETS RESPONSE:', response);

        this.recentTickets = [...response]
          .sort(
            (a, b) =>
              new Date(b.createdAt).getTime() -
              new Date(a.createdAt).getTime()
          )
          .slice(0, 5);

        this.ticketsLoading = false;

        this.cdr.detectChanges();
      },

      error: (error: unknown) => {

        console.error('Recent tickets API error:', error);

        this.ticketsError = 'Unable to load recent tickets.';
        this.ticketsLoading = false;

        this.cdr.detectChanges();
      }

    });
  }

}
