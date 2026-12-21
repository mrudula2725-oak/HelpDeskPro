import {
    Component,
    OnInit,
    ChangeDetectorRef
  } from '@angular/core';

import { CommonModule } from '@angular/common';
import { BaseChartDirective } from 'ng2-charts';

import {
  Chart,
  ChartConfiguration,
  ChartData,
  DoughnutController,
  ArcElement,
  BarController,
  BarElement,
  LineController,
  LineElement,
  PointElement,
  CategoryScale,
  LinearScale,
  Tooltip,
  Legend
} from 'chart.js';

import { Api } from '../../core/services/api';

Chart.register(
  DoughnutController,
  ArcElement,
  BarController,
  BarElement,
  LineController,
  LineElement,
  PointElement,
  CategoryScale,
  LinearScale,
  Tooltip,
  Legend
);

// Dashboard summary
interface DashboardSummary {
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

// Status response
interface TicketStatus {
  status: string;
  totalTickets: number;
}

// Priority response
interface TicketPriority {
  priorityName: string;
  totalTickets: number;
}

// Category response
interface TicketCategory {
  categoryName: string;
  totalTickets: number;
}

// Monthly response
interface MonthlyTicket {
  month: string;
  totalTickets: number;
}

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [
    CommonModule,
    BaseChartDirective
  ],
  templateUrl: './reports.html',
  styleUrl: './reports.css'
})
export class Reports implements OnInit {

  summary: DashboardSummary | null = null;

  summaryLoading = true;
  summaryError = '';

  statusLoading = true;
  statusError = '';

  priorityLoading = true;
  priorityError = '';

  categoryLoading = true;
  categoryError = '';

  monthlyLoading = true;
  monthlyError = '';

  // Ticket Status Doughnut Chart
  statusChartType = 'doughnut' as const;

  statusChartData: ChartData<'doughnut'> = {
    labels: [],
    datasets: [{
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
    }]
  };

  statusChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        position: 'bottom'
      }
    }
  };

  // Ticket Priority Bar Chart
  priorityChartType = 'bar' as const;

  priorityChartData: ChartData<'bar'> = {
    labels: [],
    datasets: [{
      label: 'Total Tickets',
      data: [],
      backgroundColor: '#3b82f6',
      borderRadius: 6
    }]
  };

  priorityChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: false
      }
    },
    scales: {
      y: {
        beginAtZero: true,
        ticks: {
          precision: 0
        }
      }
    }
  };

  // Ticket Category Bar Chart
  categoryChartType = 'bar' as const;

  categoryChartData: ChartData<'bar'> = {
    labels: [],
    datasets: [{
      label: 'Total Tickets',
      data: [],
      backgroundColor: '#8b5cf6',
      borderRadius: 6
    }]
  };

  categoryChartOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    indexAxis: 'y',
    plugins: {
      legend: {
        display: false
      }
    },
    scales: {
      x: {
        beginAtZero: true,
        ticks: {
          precision: 0
        }
      }
    }
  };

  // Monthly Ticket Line Chart
  monthlyChartType = 'line' as const;

  monthlyChartData: ChartData<'line'> = {
    labels: [],
    datasets: [{
      label: 'Total Tickets',
      data: [],
      borderColor: '#2563eb',
      backgroundColor: 'rgba(37, 99, 235, 0.12)',
      fill: true,
      tension: 0.35,
      pointRadius: 5,
      pointBackgroundColor: '#2563eb'
    }]
  };

  monthlyChartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: {
        display: false
      }
    },
    scales: {
      y: {
        beginAtZero: true,
        ticks: {
          precision: 0
        }
      }
    }
  };

  constructor(
    private api: Api,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadSummary();
    this.loadStatusReport();
    this.loadPriorityReport();
    this.loadCategoryReport();
    this.loadMonthlyReport();
  }

  loadSummary(): void {
    this.summaryLoading = true;
    this.summaryError = '';

    this.api.get<DashboardSummary>(
      'dashboard/admin'
    ).subscribe({
      next: (response) => {
        this.summary = response;
        this.summaryLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        console.error('Reports summary error:', error);
        this.summaryError = 'Unable to load report summary.';
        this.summaryLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadStatusReport(): void {
    this.statusLoading = true;
    this.statusError = '';

    this.api.get<TicketStatus[]>(
      'dashboard/charts/status'
    ).subscribe({
      next: (response) => {
        this.statusChartData = {
          labels: response.map(item => item.status),
          datasets: [{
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
          }]
        };

        this.statusLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        console.error('Status report error:', error);
        this.statusError = 'Unable to load ticket status report.';
        this.statusLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadPriorityReport(): void {
    this.priorityLoading = true;
    this.priorityError = '';

    this.api.get<TicketPriority[]>(
      'dashboard/charts/priority'
    ).subscribe({
      next: (response) => {
        this.priorityChartData = {
          labels: response.map(item => item.priorityName),
          datasets: [{
            label: 'Total Tickets',
            data: response.map(item => item.totalTickets),
            backgroundColor: '#3b82f6',
            borderRadius: 6
          }]
        };

        this.priorityLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        console.error('Priority report error:', error);
        this.priorityError = 'Unable to load ticket priority report.';
        this.priorityLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadCategoryReport(): void {
    this.categoryLoading = true;
    this.categoryError = '';

    this.api.get<TicketCategory[]>(
      'dashboard/charts/category'
    ).subscribe({
      next: (response) => {
        this.categoryChartData = {
          labels: response.map(item => item.categoryName),
          datasets: [{
            label: 'Total Tickets',
            data: response.map(item => item.totalTickets),
            backgroundColor: '#8b5cf6',
            borderRadius: 6
          }]
        };

        this.categoryLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        console.error('Category report error:', error);
        this.categoryError = 'Unable to load ticket category report.';
        this.categoryLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadMonthlyReport(): void {
    this.monthlyLoading = true;
    this.monthlyError = '';

    this.api.get<MonthlyTicket[]>(
      'dashboard/charts/monthly'
    ).subscribe({
      next: (response) => {
        this.monthlyChartData = {
          labels: response.map(item => item.month),
          datasets: [{
            label: 'Total Tickets',
            data: response.map(item => item.totalTickets),
            borderColor: '#2563eb',
            backgroundColor: 'rgba(37, 99, 235, 0.12)',
            fill: true,
            tension: 0.35,
            pointRadius: 5,
            pointBackgroundColor: '#2563eb'
          }]
        };

        this.monthlyLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: unknown) => {
        console.error('Monthly report error:', error);
        this.monthlyError = 'Unable to load monthly ticket report.';
        this.monthlyLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

}

