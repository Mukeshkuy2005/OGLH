import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ClassesService {
  private apiUrl = `${environment.apiUrl}/api/classes`; // backend endpoint

  constructor(private http: HttpClient) {}

  getAll(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  addClass(data: { 
    name: string; 
    grade: number; 
    subject: string; 
    section?: string; 
    description?: string; 
    teacherId: number; 
    schoolId: number 
  }): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  deleteClass(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getJoinCode(classId: number): Observable<{ code: string; expiresAt?: string }> {
    return this.http.get<any>(`${this.apiUrl}/join-code/${classId}`);
  }
}
