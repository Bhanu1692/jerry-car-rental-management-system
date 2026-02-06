import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { LoginRequest, AuthResult } from '../models/user.model';
import { tap } from 'rxjs/operators';
import { Observable, of } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private base = `${environment.apiBaseUrl}/auth`;
  constructor(private http: HttpClient) {}

  login(payload: LoginRequest) {
    return this.http.post<AuthResult>(`${this.base}/login`, payload)
      .pipe(tap(r => {
        localStorage.setItem('token', r.token);
        localStorage.setItem('role', r.role);
        localStorage.setItem('name', r.name);
      }));
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    localStorage.removeItem('name');
  }

  isAuthenticated() {
      if (typeof localStorage !== 'undefined') {
    return !!localStorage.getItem('token');
  }
  return false;
    // return !!localStorage.getItem('token');
  }

  getToken() { return localStorage.getItem('token'); }
  getRole() { return localStorage.getItem('role'); }
  getName() { return localStorage.getItem('name'); }
}
