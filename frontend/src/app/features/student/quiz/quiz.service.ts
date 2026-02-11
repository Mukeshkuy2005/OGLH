import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../../environments/environment';

const MOCK_QUESTIONS = {
  lessonId: 1,
  questions: [
    { text: 'Which device converts sunlight into electrical energy?', options: ['Wind Turbine', 'Solar Panel', 'Water Pump', 'Electric Heater'], correctOptionIndex: 1 },
    { text: 'What is the main source of solar energy?', options: ['Moon', 'Sun', 'Stars', 'Earth'], correctOptionIndex: 1 },
    { text: 'Solar panels work best in:', options: ['Darkness', 'Shade', 'Direct sunlight', 'Rain'], correctOptionIndex: 2 }
  ]
};

@Injectable({
  providedIn: 'root'
})
export class QuizService {
  private base = `${environment.apiUrl}/api/quiz`;

  constructor(private http: HttpClient) {}

  getQuizQuestions(lessonId: number = 1): Observable<any> {
    return this.http.get<any>(`${this.base}/${lessonId}`).pipe(
      catchError(() => of(MOCK_QUESTIONS))
    );
  }

  /** Submit quiz. Backend uses authenticated user's ID from JWT. */
  submitQuiz(lessonId: number, classId: number | null, answers: { questionIndex: number; selectedOptionIndex: number }[]): Observable<any> {
    return this.http.post<any>(`${this.base}/submit`, {
      lessonId,
      classId: classId ?? undefined,
      answers
    }).pipe(
      catchError(() => of({ score: 0, total: answers.length, correct: 0 }))
    );
  }

  /** Save standalone quiz/mini-game result. Backend uses authenticated user from JWT. */
  saveQuizResult(score: number, lessonId?: number, classId?: number): Observable<any> {
    const body: any = { score };
    if (lessonId != null) body.lessonId = lessonId;
    if (classId != null) body.classId = classId;
    return this.http.post<any>(`${this.base}/results`, body).pipe(
      catchError(() => of({ message: 'Result saved' }))
    );
  }
}
