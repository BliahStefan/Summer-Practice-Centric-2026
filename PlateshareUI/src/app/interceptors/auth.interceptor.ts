import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { catchError, switchMap, throwError } from 'rxjs';
import { Router } from '@angular/router';

// Functional HTTP interceptor that runs before every outgoing request.
// It reads the stored JWT from AuthService and adds it to the Authorization header
// so protected API endpoints (e.g. [Authorize] or [Authorize(Roles = "Admin")]) accept the request.
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  
  const token = authService.getToken();
  

  // Only attach the header when a token exists.
  let authReq = req;
  if (token) {
    authReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {

      if (error.status !== 401) {
        return throwError(() => error);
      }

      if (req.url.includes('/refreshToken') || req.url.includes('/login')) {
        authService.logout().subscribe();
        router.navigate(['/login']);
        return throwError(() => error);
      }

      return authService.refreshToken().pipe(
        switchMap(response => {
          
          const retriedReq = req.clone({
            setHeaders: { Authorization: `Bearer ${response.accessToken}` }
          });
          return next(retriedReq);
        }),
        catchError(refreshError => {
          authService.logout().subscribe();
          router.navigate(['/login']);
          return throwError(() => refreshError);
        })
      );
    })
  );
};
