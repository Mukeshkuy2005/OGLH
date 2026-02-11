import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SchoolUser {
  id: number;
  name: string;
  email: string;
  role: string;
}

@Injectable({ providedIn: 'root' })
export class SchoolsService {
  private base = `${environment.apiUrl}/api/school`;

  constructor(private http: HttpClient) {}

  getSchools(): Observable<{ id: number; name: string }[]> {
    return this.http.get<{ id: number; name: string }[]>(`${this.base}/list`);
  }

  getUsers(): Observable<SchoolUser[]> {
    return this.http.get<SchoolUser[]>(`${this.base}/users`);
  }
}
