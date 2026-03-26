import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { tap, catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

const USER_ID_KEY = 'auth_user_id';
const SCHOOL_ID_KEY = 'auth_school_id';
const USER_NAME_KEY = 'auth_user_name';

export interface LoginCredentials {
  email: string;
  password: string;
}

export interface RegisterCredentials {
  name: string;
  email: string;
  password: string;
  school: string;
  role: 'school' | 'teacher' | 'student';
}

/** Decodes JWT payload without external deps. Returns null on failure. */
function decodeJwtPayload(token: string): Record<string, unknown> | null {
  try {
    const parts = token.split('.');
    if (parts.length !== 3) return null;
    const payload = parts[1];
    const decoded = atob(payload.replace(/-/g, '+').replace(/_/g, '/'));
    return JSON.parse(decoded) as Record<string, unknown>;
  } catch {
    return null;
  }
}

/** Extracts user ID from JWT. Supports sub, nameid, and nameidentifier claims. */
function getUserIdFromPayload(p: Record<string, unknown> | null): number | null {
  if (!p) return null;
  const raw = (p['sub'] ?? p['nameid'] ?? p['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier']) as string | undefined;
  if (raw == null) return null;
  const id = parseInt(String(raw), 10);
  return isNaN(id) ? null : id;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  constructor(private http: HttpClient) {}

  /** 🧩 LOGIN – backend expects only email and password */
  login(credentials: LoginCredentials): Observable<any> {
    const url = `${environment.apiUrl}/api/auth/login`;
    const body = { email: credentials.email, password: credentials.password };
    return this.http.post<any>(url, body).pipe(
      tap(response => {
        if (response?.token) {
          this.setToken(response.token);
          const role = response.user?.role ? String(response.user.role).toLowerCase() : '';
          this.setUserRole(role);
          if (response.user?.id != null)
            this.setUserId(response.user.id);
          else
            this.setUserIdFromToken(response.token);
          if (response.user?.schoolId != null)
            this.setSchoolId(response.user.schoolId);
          if (response.user?.username)
            localStorage.setItem(USER_NAME_KEY, response.user.username);
        }
      }),
      catchError(err => throwError(() => err))
    );
  }

  /** 🧠 REGISTER – backend expects username, email, password, role */
  register(credentials: RegisterCredentials): Observable<any> {
    const roleMap: Record<string, string> = {
      'student': 'Student',
      'teacher': 'Teacher',
      'school': 'School',
      'Student': 'Student',
      'Teacher': 'Teacher',
      'School': 'School'
    };
    const mappedRole = roleMap[credentials.role] || 'Student';
    const payload = {
      username: credentials.name,
      email: credentials.email,
      password: credentials.password,
      role: mappedRole,
      schoolName: credentials.school
    };
    const url = `${environment.apiUrl}/api/auth/register`;
    return this.http.post<any>(url, payload).pipe(
      tap(response => {
        if (response?.token && response?.user) {
          this.setToken(response.token);
          const role = response.user.role ? String(response.user.role).toLowerCase() : '';
          this.setUserRole(role);
          if (response.user?.id != null)
            this.setUserId(response.user.id);
          else
            this.setUserIdFromToken(response.token);
          if (response.user?.schoolId != null)
            this.setSchoolId(response.user.schoolId);
          if (response.user?.username)
            localStorage.setItem(USER_NAME_KEY, response.user.username);
        }
      }),
      catchError(err => throwError(() => err))
    );
  }

  /** 🔐 AUTH STATE HELPERS */
  isAuthenticated(): boolean {
    return !!localStorage.getItem('auth_token');
  }

  getUserRole(): string {
    return localStorage.getItem('auth_role') || '';
  }

  getCurrentUser(): { username: string; role: string; id?: number } | null {
    const username = localStorage.getItem(USER_NAME_KEY);
    if (!username) return null;
    return {
      username,
      role: this.getUserRole(),
      id: this.getUserId() ?? undefined
    };
  }

  getToken(): string | null {
    return localStorage.getItem('auth_token');
  }

  /** Returns current user ID. Uses stored value first, falls back to JWT decode. */
  getUserId(): number | null {
    const stored = localStorage.getItem(USER_ID_KEY);
    if (stored != null) {
      const id = parseInt(stored, 10);
      if (!isNaN(id)) return id;
    }
    return this.getUserIdFromToken();
  }

  setToken(token: string): void {
    localStorage.setItem('auth_token', token);
  }

  setUserRole(role: string): void {
    localStorage.setItem('auth_role', (role || '').toString().toLowerCase());
  }

  setUserId(id: number): void {
    localStorage.setItem(USER_ID_KEY, String(id));
  }

  getSchoolId(): number | null {
    const v = localStorage.getItem(SCHOOL_ID_KEY);
    if (v == null) return null;
    const n = parseInt(v, 10);
    return isNaN(n) ? null : n;
  }

  setSchoolId(id: number): void {
    localStorage.setItem(SCHOOL_ID_KEY, String(id));
  }

  private setUserIdFromToken(token: string): void {
    const id = this.getUserIdFromTokenInner(token);
    if (id != null) this.setUserId(id);
  }

  private getUserIdFromToken(): number | null {
    const token = this.getToken();
    return token ? this.getUserIdFromTokenInner(token) : null;
  }

  private getUserIdFromTokenInner(token: string): number | null {
    return getUserIdFromPayload(decodeJwtPayload(token));
  }

  logout(): void {
    localStorage.removeItem('auth_token');
    localStorage.removeItem('auth_role');
    localStorage.removeItem(USER_ID_KEY);
    localStorage.removeItem(SCHOOL_ID_KEY);
    localStorage.removeItem(USER_NAME_KEY);
  }
}
