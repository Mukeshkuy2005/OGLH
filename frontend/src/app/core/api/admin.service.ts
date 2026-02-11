import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private base = `${environment.apiUrl}/api/admin`;

  constructor(private http: HttpClient) {}

  getAllUsers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/users`);
  }

  getAuditLogs(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/audit/logs`);
  }

  getSchoolSubscriptions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/schools/subscriptions`);
  }

  upsertSubscription(payload: any): Observable<any> {
    return this.http.post<any>(`${this.base}/schools/subscription`, payload);
  }

  assignTeacherToClass(classId: number, teacherId: number): Observable<any> {
    return this.http.post<any>(`${this.base}/classes/assign-teacher`, { classId, teacherId });
  }

  getClassTeachers(classId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/classes/teachers/${classId}`);
  }

  getDashboardSummary(): Observable<any> {
    return this.http.get<any>(`${this.base}/dashboard/summary`);
  }
}
