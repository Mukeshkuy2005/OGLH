import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';

const MOCK_BADGES = [
  { badgeName: 'First Lesson', description: 'Completed your first lesson!', earnedAt: new Date().toISOString() },
  { badgeName: 'Quiz Master', description: 'Scored 100% on a quiz', earnedAt: new Date().toISOString() }
];

const MOCK_LEADERBOARD = [
  { userId: 1, username: 'Student A', score: 95, rank: 1 },
  { userId: 2, username: 'Student B', score: 88, rank: 2 },
  { userId: 3, username: 'Student C', score: 82, rank: 3 }
];

@Injectable({ providedIn: 'root' })
export class GamificationService {
  private base = `${environment.apiUrl}/api/gamification`;

  constructor(private http: HttpClient) {}

  getUserBadges(userId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/badges/${userId}`).pipe(
      catchError(() => of(MOCK_BADGES))
    );
  }

  getClassLeaderboard(classId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/leaderboard/${classId}`).pipe(
      catchError(() => of(MOCK_LEADERBOARD))
    );
  }

  getMyClassLeaderboard(): Observable<any[]> {
    return this.http.get<any[]>(`${this.base}/leaderboard/my-class`).pipe(
      catchError(() => of(MOCK_LEADERBOARD))
    );
  }

  generateGame(assignmentId: number): Observable<any> {
    return this.http.post<any>(`${this.base}/generate-game/${assignmentId}`, {});
  }

  submitScore(assignmentId: number, score: number): Observable<any> {
    return this.http.post<any>(`${this.base}/submit-score/${assignmentId}`, score);
  }
}
