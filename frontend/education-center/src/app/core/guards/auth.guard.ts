import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { CenterContextService } from '../services/center-context.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.isLoggedIn) return true;
  return router.createUrlTree(['/login']);
};

export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.isLoggedIn && (auth.isCenterAdmin || auth.isOwner)) return true;
  if (auth.isLoggedIn && auth.isTeacher) return router.createUrlTree(['/teacher']);
  return router.createUrlTree(['/login']);
};

export const ownerOnlyGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.isLoggedIn && auth.isOwner) return true;
  return router.createUrlTree(['/dashboard']);
};

export const centerContextGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const ctx = inject(CenterContextService);
  const router = inject(Router);
  if (!auth.isOwner) return true;
  if (ctx.hasActiveCenter) return true;
  return router.createUrlTree(['/centers']);
};

export const teacherGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.isLoggedIn && auth.isTeacher) return true;
  if (auth.isLoggedIn && (auth.isOwner || auth.isCenterAdmin)) return router.createUrlTree(['/dashboard']);
  return router.createUrlTree(['/login']);
};

export const loginGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (!auth.isLoggedIn) return true;
  if (auth.isTeacher) return router.createUrlTree(['/teacher']);
  if (auth.isOwner) return router.createUrlTree(['/centers']);
  return router.createUrlTree(['/dashboard']);
};
