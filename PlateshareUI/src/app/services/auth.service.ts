import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { tap } from 'rxjs';
import { AuthResponse } from '../models/auth.interface';
import { User } from '../models/user.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Base URL for the .NET AuthController endpoints.
  private readonly apiUrl = `${environment.apiUrl}/api/Auth`;

  // Key used to persist the JWT access token in localStorage.
  private readonly tokenKey = 'access_token';

  // Internal writable signal holding the current email (null when logged out).
  private readonly _user = signal<User | null>(this.parseUserInfoFromToken());

  // Read-only view of the email exposed to the rest of the app.
  public readonly user = this._user.asReadonly();

  // Derived signal: true when a email is stored (user is logged in).
  public readonly isLoggedIn = computed(() => this.user()?.username !== undefined);

  constructor(private readonly http: HttpClient) {}

  // POST /login — send credentials, store the returned token on success.
  // withCredentials: true is required so the browser accepts the refreshToken cookie
  // that the API sets in the response (Set-Cookie header).
  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, { email, password }, { withCredentials: true }).pipe(
      tap(response => this.storeToken(response.accessToken))
    );
  }

  // POST /register — create an account and immediately log in with the returned token.
  // withCredentials: true is needed here for the same reason as login.
  register(username: string,email:string, password: string) {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, { username,email, password }, { withCredentials: true }).pipe(
      tap(response => this.storeToken(response.accessToken))
    );
  }

  // POST /logout — tell the API to invalidate the refresh token cookie.
  // The Authorization header is added automatically by the auth interceptor.
  logout() {
    return this.http.post<void>(`${this.apiUrl}/logout?username=${this._user()?.username}`, {}, { withCredentials: true }).pipe(
      tap(() => this.clearToken())
    );
    
  }

  // Returns the stored JWT or null if the user is not logged in.
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  // Store the token and update the email signal.
  private storeToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
    this._user.set(this.parseUserInfoFromToken());
  }

  // Remove the token and clear the email signal.
  private clearToken(): void {
    localStorage.removeItem(this.tokenKey);
    this._user.set(null);
  }

  isAdmin() : boolean {
    return this.user()?.role == "Admin";
  }

  // Decode the JWT payload (middle segment) and read the email claim.
  // ASP.NET Core writes ClaimTypes.Name as "unique_name" in older JWT libraries
  // and as the full URI in newer ones — so we check the most common keys.
  private parseUserInfoFromToken(): User | null {
    const token = localStorage.getItem(this.tokenKey);
    if (!token) {
      return null;
    }

    try {
      const payload = JSON.parse(atob(token.split('.')[1]));

      const id = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];
      const email = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'];
      const username = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'];
      const role = payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      if (!id || !username) {
          return null;
      }

      const user: User = { id, email, username, role };

      return user;
        
    } catch(error) {
      console.error('[ERROR] Failed to parse token:', error);
      return null;
    }
  }

  refreshToken() {
    return this.http.post<AuthResponse>(`${this.apiUrl}/refreshToken`, {}, { withCredentials: true }).pipe(
      tap(response => {
        this.storeToken(response.accessToken);
      })
    );
  }

  updateUsername(username: string): void {
  const current = this._user();
  if (current) {
    this._user.set({ ...current, username });
  }
}
  

  forgotPassword(email: string) {
    return this.http.post<{ message: string }>(`${this.apiUrl}/forgot-password`, { email });
  }

  resetPassword(resetToken: string, newPassword: string) {
    return this.http.post<{ message: string }>(`${this.apiUrl}/reset-password`, { resetToken, newPassword });
  }
  
}
