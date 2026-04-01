import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { AuthSession } from '../../models/auth-session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storageKey = 'techchallenge-session';
  private readonly baseUrl = 'https://localhost:44357/api/auth';
  private readonly sessionState = signal<AuthSession | null>(this.readSession());

  readonly session = this.sessionState.asReadonly();
  readonly isAuthenticated = computed(() => this.sessionState() !== null);
  readonly role = computed(() => this.sessionState()?.role ?? 'guest');
  readonly isAdmin = computed(() => this.role() === 'admin');
  readonly canEditAddresses = computed(() => ['admin', 'user'].includes(this.role()));

  login(username: string, password: string): Observable<AuthSession> {
    return this.http
      .post<AuthSession>(`${this.baseUrl}/login`, { username, password })
      .pipe(tap((session) => this.setSession(session)));
  }

  logout(): void {
    this.sessionState.set(null);
    localStorage.removeItem(this.storageKey);
  }

  getToken(): string | null {
    return this.sessionState()?.token ?? null;
  }

  private setSession(session: AuthSession): void {
    this.sessionState.set(session);
    localStorage.setItem(this.storageKey, JSON.stringify(session));
  }

  private readSession(): AuthSession | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) {
      return null;
    }

    try {
      return JSON.parse(raw) as AuthSession;
    } catch {
      localStorage.removeItem(this.storageKey);
      return null;
    }
  }
}
