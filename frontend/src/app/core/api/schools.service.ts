import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, BehaviorSubject } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SchoolUser {
  id: number;
  name: string;
  email: string;
  role: string;
  className?: string; // class name for display
}

export interface UpdateProfileDto {
  schoolName: string;
  location?: string;
  description?: string;
  contactPerson?: string;
  website?: string;
  phone?: string;
  officialEmail?: string;
  establishedDate?: Date;
}

@Injectable({ providedIn: 'root' })
export class SchoolsService {
  private base = `${environment.apiUrl}/api/school`;
  private readonly SCHOOL_NAME_KEY = 'oglh_school_name';

  /** Emits every time the school name changes — sidebar subscribes to this. */
  readonly schoolName$ = new BehaviorSubject<string>(
    localStorage.getItem('oglh_school_name') ?? 'OGLH Admin'
  );

  constructor(private http: HttpClient) {}

  getSchools(): Observable<{ id: number; name: string }[]> {
    return this.http.get<{ id: number; name: string }[]>(`${this.base}/list`);
  }

  getUsers(): Observable<SchoolUser[]> {
    return this.http.get<SchoolUser[]>(`${this.base}/users`);
  }

  getProfile(): Observable<any> {
    return this.http.get<any>(`${this.base}/profile`).pipe(
      tap((data) => {
        if (data?.schoolName) this.setSchoolName(data.schoolName);
      })
    );
  }

  updateProfile(dto: UpdateProfileDto): Observable<any> {
    return this.http.put<any>(`${this.base}/profile`, dto).pipe(
      tap((data) => {
        if (data?.schoolName) this.setSchoolName(data.schoolName);
      })
    );
  }

  addUser(user: any): Observable<any> {
    return this.http.post<any>(`${this.base}/users`, user);
  }

  /** Persist the school name and notify all subscribers. */
  setSchoolName(name: string): void {
    localStorage.setItem(this.SCHOOL_NAME_KEY, name);
    this.schoolName$.next(name);
  }

  /** Read the cached school name (falls back to empty string). */
  getSchoolName(): string {
    return localStorage.getItem(this.SCHOOL_NAME_KEY) ?? '';
  }
}
