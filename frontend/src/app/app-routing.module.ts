// src/app/app.routes.ts
import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const appRoutes: Routes = [
  {
    path: '',
    loadChildren: () =>
      import('./features/public/public-routing.module').then(m => m.PUBLIC_ROUTES)
  },
  {
    path: 'school',
    loadChildren: () =>
      import('./features/school/school-routing.module').then(m => m.SCHOOL_ROUTES),
    canActivate: [authGuard]
  },
  {
    path: 'teacher',
    loadChildren: () =>
      import('./features/teacher/teacher-routing.module').then(m => m.TEACHER_ROUTES),
    canActivate: [authGuard]
  },
  {
    path: 'student',
    loadChildren: () =>
      import('./features/student/student-routing.module').then(m => m.STUDENT_ROUTES),
    canActivate: [authGuard]
  },
  { path: '**', redirectTo: '' }
];
