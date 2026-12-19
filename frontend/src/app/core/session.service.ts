import { Injectable, signal } from '@angular/core';
import { User } from './models';

const TOKEN_KEY = 'internconnect-token';

/** Holds the JWT and the logged-in user. The token lives in sessionStorage, so it ends with the tab. */
@Injectable({ providedIn: 'root' })
export class SessionService {
  readonly token = signal<string | null>(this.read());
  readonly user = signal<User | null>(null);

  start(token: string) {
    this.token.set(token);
    try {
      sessionStorage.setItem(TOKEN_KEY, token);
    } catch {
      /* storage unavailable: the session lasts until the page is reloaded */
    }
  }

  clear() {
    this.token.set(null);
    this.user.set(null);
    try {
      sessionStorage.removeItem(TOKEN_KEY);
    } catch {
      /* ignore */
    }
  }

  private read(): string | null {
    try {
      return sessionStorage.getItem(TOKEN_KEY);
    } catch {
      return null;
    }
  }
}
