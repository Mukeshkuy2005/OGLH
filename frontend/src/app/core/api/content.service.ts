import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

const MOCK_LESSONS = [
  { id: 1, title: 'Math - Algebra Basics', grade: 5, subject: 'Math', language: 'English', filePath: '/assets/sample.pdf' },
  { id: 2, title: 'Science - Solar Energy', grade: 6, subject: 'Science', language: 'English', filePath: '/assets/sample.pdf' },
  { id: 3, title: 'Geography - India Map', grade: 7, subject: 'Geography', language: 'English', filePath: '/assets/sample.pdf' }
];

@Injectable({ providedIn: 'root' })
export class ContentService {
  private base = `${environment.apiUrl}/api/content`;

  constructor(private http: HttpClient) {}

  getLessons(filters?: { grade?: number; subject?: string; language?: string }): Observable<any[]> {
    let params = new HttpParams();
    if (filters?.grade != null) params = params.set('grade', String(filters.grade));
    if (filters?.subject) params = params.set('subject', filters.subject);
    if (filters?.language) params = params.set('language', filters.language);

    return this.http.get<any[]>(`${this.base}/lessons`, { params }).pipe(
      catchError(() => of(MOCK_LESSONS))
    );
  }

  getLesson(id: number): Observable<any> {
    return this.http.get<any>(`${this.base}/lessons/${id}`).pipe(
      catchError(() => of(MOCK_LESSONS[0] ?? { id, title: 'Sample Lesson', grade: 5, subject: 'Math', description: 'Sample content' }))
    );
  }

  /** Create lesson. Backend uses current user from JWT. Payload: title, grade, subject, language, description, filePath? */
  createLesson(payload: { title: string; grade: number; subject: string; language: string; description: string; filePath?: string }): Observable<any> {
    return this.http.post<any>(`${this.base}/lessons`, payload);
  }
}
