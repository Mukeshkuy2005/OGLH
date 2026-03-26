import { Routes } from '@angular/router';

// --- School Layout ---
import { SchoolComponent } from './school.component';

// --- Dashboard ---
import { DashboardComponent } from './dashboard/dashboard.component';

// --- User Management ---
import { UserManagementComponent } from './user-management/user-list/user-list.component';

// --- Manage Classes ---
import { ClassesListComponent } from './manage-classes/classes-list/classes-list.component';
import { ClassFormComponent } from './manage-classes/class-form/class-form.component';

// --- Analytics & Reports ---
import { ReportsDashboardComponent } from './analytics-reports/reports-dashboard/reports-dashboard.component';
import { PerformanceChartComponent } from './analytics-reports/performance-chart/performance-chart.component';

// --- Settings ---
import { SettingsComponent } from './settings/settings.component';

// --- Profile ---
import { ProfileComponent } from './profile/profile.component';

export const SCHOOL_ROUTES: Routes = [
  {
    path: '',
    component: SchoolComponent,
    children: [
      // 🧭 Dashboard
      { path: 'dashboard', component: DashboardComponent },

      // 👤 Profile
      { path: 'profile', component: ProfileComponent },

      // 👥 User Management
      { path: 'user-management', component: UserManagementComponent },

      // 🏫 Manage Classes
      { path: 'manage-classes', component: ClassesListComponent },
      { path: 'manage-classes/form', component: ClassFormComponent }, // add/edit page

      // 📊 Analytics & Reports
      { path: 'analytics-reports', component: ReportsDashboardComponent },
      { path: 'analytics-reports/performance', component: PerformanceChartComponent },

      // ⚙️ Settings
      { path: 'settings', component: SettingsComponent },

      // Default redirect
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
    ]
  }
];
