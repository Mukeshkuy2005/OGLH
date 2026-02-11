import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

export interface SyncProgressRequest {
  userId: number;
  events: { eventType: string; payload: string }[];
}

const MOCK_PROGRESS = { userId: 1, lessonsCompleted: 5, averageScore: 85, badges: ['First Lesson', 'Quiz Master'] };

@Injectable({ providedIn: 'root' })
export class ProgressService {
  private base = `${environment.apiUrl}/api/progress`;

  constructor(private http: HttpClient) {}

  sync(request: SyncProgressRequest): Observable<any> {
    return this.http.post<any>(`${this.base}/sync`, request).pipe(
      catchError(() => of({ message: 'Sync simulated' }))
    );
  }

  getUserProgress(userId: number): Observable<any> {
    return this.http.get<any>(`${this.base}/user/${userId}`).pipe(
      catchError(() => of(MOCK_PROGRESS))
    );
  }

  getClassProgress(classId: number): Observable<any> {
    return this.http.get<any>(`${this.base}/class/${classId}`).pipe(
      catchError(() => of({ classId, students: [] }))
    );
  }
}
