import { Routes } from '@angular/router';

import { Login } from './features/auth/login/login';

import { Dashboard as AdminDashboard } from './features/admin/dashboard/dashboard';
import { Dashboard as AgentDashboard } from './features/agent/dashboard/dashboard';
import { Dashboard as EmployeeDashboard } from './features/employee/dashboard/dashboard';

import { Reports } from './features/reports/reports';

import { TicketHistory } from './features/tickets/ticket-history/ticket-history';
import { TicketDetails } from './features/tickets/ticket-details/ticket-details';
import { TicketList } from './features/tickets/ticket-list/ticket-list';

export const routes: Routes = [

  {
    path: '',
    component: Login
  },

  {
    path: 'admin',
    component: AdminDashboard
  },

  {
    path: 'admin/reports',
    component: Reports
  },

  {
    path: 'agent',
    component: AgentDashboard
  },

  {
    path: 'employee',
    component: EmployeeDashboard
  },

  // Ticket History — keep before Ticket Details
  {
    path: 'tickets/:id/history',
    component: TicketHistory
  },

  // Ticket Details
  {
    path: 'tickets/:id',
    component: TicketDetails
  },

  {
    path: 'tickets',
    component: TicketList
  },

  // Wildcard route — always last
  {
    path: '**',
    redirectTo: ''
  }

];
