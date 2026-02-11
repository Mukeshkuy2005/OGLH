import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { getErrorMessage } from './error.utils';

@Injectable({ providedIn: 'root' })
export class ClassesService {
  private base = `${environment.apiUrl}/api/classes`;

  constructor(private http: HttpClient) {}

  /** Join class using code. Backend uses authenticated user's ID from JWT. */
  joinClass(code: string): Observable<any> {
    return this.http.post<any>(`${this.base}/join`, { code: code.trim() }).pipe(
      catchError(err => {
        console.error('Join class failed', err);
        return of({ message: getErrorMessage(err, 'Failed to join class') });
      })
    );
  }
}
