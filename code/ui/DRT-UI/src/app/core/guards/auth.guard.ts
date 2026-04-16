import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';
import { StorageService } from '../services/storage.service';

/**
 * Auth Guard
 * Protects routes that require authentication
 * Redirects to login if user is not authenticated
 */
export const authGuard: CanActivateFn = (route, state) => {
  const storageService = inject(StorageService);
  const router = inject(Router);
  
  const token = storageService.getToken();
  
  if (token) {
    return true;
  }
  
  // Store the attempted URL for redirecting after login
  storageService.setItem('redirectUrl', state.url);
  
  // Redirect to login page
  router.navigate(['/login']);
  return false;
};
