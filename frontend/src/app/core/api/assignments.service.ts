import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AssignmentsService {
  private base = `${environment.apiUrl}/api/assignments`;

  constructor(private http: HttpClient) {}

  /** List assignments for current teacher. Backend uses JWT. */
  getTeacherAssignments(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/teacher`);
  }

  /** List assignments for current student. Backend uses JWT. */
  getStudentAssignments(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/student`);
  }

  /** Assign lesson to class. Backend uses current user from JWT. */
  assignLesson(lessonId: number, classId: number): Observable<any> {
    return this.http.post<any>(`${this.base}/assign/${lessonId}`, { classId });
  }

  getAssignmentStatus(assignmentId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/${assignmentId}/status`);
  }

  gradeAssignment(assignmentId: number, studentId: number, score: number): Observable<any> {
    return this.http.patch<any>(`${this.base}/${assignmentId}/grade`, { studentId, score });
  }

  getAssignment(assignmentId: number): Observable<any> {
    return this.http.get<any>(`${this.base}/${assignmentId}`);
  }
}
