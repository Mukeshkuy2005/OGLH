import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Class {
  classId: number;
  name: string;
  grade: number;
  subject: string;
  teacher?: string;
  students?: number;
}

@Injectable({ providedIn: 'root' })
export class ClassesService {
  private http = inject(HttpClient);
  private base = `${environment.apiUrl}/api/classes`;

  getClasses(): Observable<Class[]> {
    return this.http.get<Class[]>(this.base);
  }

  createClass(data: any): Observable<any> {
    return this.http.post<any>(this.base, data);
  }

  deleteClass(id: number): Observable<any> {
    return this.http.delete(`${this.base}/${id}`);
  }

  joinClass(code: string): Observable<any> {
    return this.http.post<any>(`${this.base}/join`, { code });
  }
}
