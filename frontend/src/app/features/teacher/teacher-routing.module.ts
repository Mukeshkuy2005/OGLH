import { Routes } from '@angular/router';
import { TeacherComponent } from './teacher.component';

export const TEACHER_ROUTES: Routes = [
  {
    path: '',
    component: TeacherComponent,
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'classes',
        loadComponent: () =>
          import('./classes/classes.component').then(m => m.ClassesComponent)
      },
      {
        path: 'assignments',
        loadComponent: () =>
          import('./assignments/assignments.component').then(m => m.AssignmentsComponent)
      },
      {
        path: 'lessons',
        loadComponent: () =>
          import('./lessons/lessons.component').then(m => m.LessonsComponent)
      },
      {
        path: 'class-progress',
        loadComponent: () =>
          import('./class-progress/class-progress.component').then(m => m.ClassProgressComponent)
      },
      {
        path: 'class-progress/:classId',
        loadComponent: () =>
          import('./class-progress/class-progress.component').then(m => m.ClassProgressComponent)
      },
      {
        path: 'settings',
        loadComponent: () =>
          import('../school/settings/settings.component').then(m => m.SettingsComponent)
      },
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      }
    ]
  }
];
