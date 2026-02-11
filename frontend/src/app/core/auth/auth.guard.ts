import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const authService = inject(AuthService);
  
  if (!authService.isAuthenticated()) {
    router.navigate(['/login']);
    return false;
  }

  // Get the first segment of the URL which indicates role (school/teacher/student)
  const requiredRole = state.url.split('/')[1];
  const userRole = authService.getUserRole();

  if (requiredRole !== userRole) {
    // If user tries to access a route they don't have access to,
    // redirect them to their appropriate dashboard
    router.navigate([`/${userRole}/dashboard`]);
    return false;
  }

  return true;
};
