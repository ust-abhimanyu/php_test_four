import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly tokenKey = 'token';
  isLoggedIn() { return !!this.getToken(); }
  getToken(): string | null { return localStorage.getItem(this.tokenKey); }
  setToken(t: string) { localStorage.setItem(this.tokenKey, t); }
  logout() { localStorage.removeItem(this.tokenKey); }
}
