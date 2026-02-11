import { Injectable } from '@angular/core';
import { of } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  getLessons() {
    const lessons = [
      { title: 'Chapter 5: Algebra Basics', subject: 'Mathematics' },
      { title: 'Laws of Motion', subject: 'Science' },
      { title: 'The Mughal Empire', subject: 'History' }
    ];
    return of(lessons);
  }
}
