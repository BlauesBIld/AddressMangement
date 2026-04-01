import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth';

export function roleGuard(allowedRoles: Array<'admin' | 'user'>): CanActivateFn {
  return () => {
    const authService = inject(AuthService);
    const router = inject(Router);

    if (allowedRoles.includes(authService.role() as 'admin' | 'user')) {
      return true;
    }

    return router.createUrlTree(['/login']);
  };
}
