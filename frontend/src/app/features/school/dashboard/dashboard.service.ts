// src/app/features/school/dashboard/dashboard.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, delay } from 'rxjs';
import { environment } from '../../../../environments/environment';

export interface DashboardStats {
  totalStudents: number;
  totalTeachers: number;
  totalClasses: number;
  pendingSyncs: number;
}

export interface Student {
  id: string;
  name: string;
  className: string;
  score: number;
}

export interface SyncLog {
  deviceId: string;
  user: string;
  lastAttempt: string; // e.g. "1h ago" or ISO timestamp
}

@Injectable({
  providedIn: 'root',
})
export class DashboardService {
  // real API base
  private base = `${environment.apiUrl}/api/school`;

  constructor(private http: HttpClient) {}

  getStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.base}/dashboard/stats`);
  }

  getTopStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(`${this.base}/dashboard/top-students`);
  }

  getClassSummaries(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/dashboard/class-summary`);
  }

  getPendingSyncs(): Observable<SyncLog[]> {
    return this.http.get<SyncLog[]>(`${this.base}/sync/pending`);
  }

  // Trigger sync — this would call backend to start sync and return status
  triggerSync(): Observable<void> {
    return this.http.post<void>(`${this.base}/sync/trigger`, {});
  }
}
