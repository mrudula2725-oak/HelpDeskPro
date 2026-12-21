import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { Api } from './api';

export interface LoginResponse {
  message: string;
  token: string;
  user: {
    id: number;
    username: string;
    createdAt: string;
  };
}

export interface JwtPayload {
  nameid?: string;
  sub?: string;
  unique_name?: string;
  role?: string;
  'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'?: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {
  private readonly tokenKey = 'helpdesk_token';
  private readonly userKey = 'helpdesk_user';

  constructor(private api: Api) { }

  login(username: string, password: string): Observable<LoginResponse> {
    return this.api.post<LoginResponse>('auth/login', {
      username,
      password
    }).pipe(
      tap(response => {
        localStorage.setItem(this.tokenKey, response.token);
        localStorage.setItem(this.userKey, JSON.stringify(response.user));
      })
    );
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  getUser(): LoginResponse['user'] | null {
    const user = localStorage.getItem(this.userKey);
    return user ? JSON.parse(user) : null;
  }

  getRole(): string | null {
    const token = this.getToken();

    if (!token) {
      return null;
    }

    try {
      const payload = JSON.parse(atob(token.split('.')[1])) as JwtPayload;

      return (
        payload.role ??
        payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] ??
        null
      );
    } catch {
      return null;
    }
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
  }
}
