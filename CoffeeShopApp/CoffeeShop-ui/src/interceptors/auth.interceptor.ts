import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth-service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const token = localStorage.getItem('token');
  const authService = inject(AuthService);


  if (token) {
    const clonedRequest = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` },
    });
    return next(clonedRequest).pipe(
      catchError((err) => {
        if(err.status === 401) {
          authService.logout();
        } else if(err.status === 403) {
          router.navigate(['/403']);
        }
        return throwError(() => err);
      })
    )
  }
  return next(req);
};
