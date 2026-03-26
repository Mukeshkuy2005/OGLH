import { Routes } from '@angular/router';
import { StudentComponent } from './student.component';

export const STUDENT_ROUTES: Routes = [
  {
    path: '',
    component: StudentComponent,
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./dashboard/dashboard.component').then(m => m.DashboardComponent)
      },
      {
        path: 'join-class',
        loadComponent: () =>
          import('./join-class/join-class.component').then(m => m.JoinClassComponent)
      },
      {
        path: 'lessons',
        loadComponent: () =>
          import('./lessons-assignments/lessons-assignments.component').then(m => m.AssignmentsComponent)
      },
      {
        path: 'assignments',
        loadComponent: () =>
          import('./lessons-assignments/lessons-assignments.component').then(m => m.AssignmentsComponent)
      },
      {
        path: 'quiz',
        loadComponent: () =>
          import('./quiz/quiz.component').then(m => m.QuizComponent)
      },
      {
        path: 'game/:id',
        loadComponent: () =>
          import('../gamification/mini-games/game/game.component').then(m => m.GameComponent)
      },
      {
        path: 'progress',
        loadComponent: () =>
          import('./progress-badges/progress-badges.component').then(m => m.ProgressBadgesComponent)
      },
      {
        path: 'downloads',
        loadComponent: () =>
          import('./my-downloads/my-downloads.component').then(m => m.MyDownloadsComponent)
      },
      {
        path: 'leaderboard',
        loadComponent: () =>
          import('../gamification/leaderboard/leaderboard.component').then(m => m.LeaderboardComponent)
      },
      {
        path: 'rewards',
        loadComponent: () =>
          import('../gamification/rewards/rewards.component').then(m => m.RewardsComponent)
      },
      {
        path: 'mini-games',
        loadComponent: () =>
          import('../gamification/mini-games/math-game/math-game.component').then(m => m.MathGameComponent)
      },
      {
        path: 'settings',
        loadComponent: () =>
          import('./settings/settings.component').then(m => m.SettingsComponent)
      },
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      }
    ]
  }
];
