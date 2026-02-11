import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';

export interface Lesson {
  id: number;
  title: string;
  grade: number;
  size: string;
  downloaded?: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class MyDownloadsService {
  private lessons: Lesson[] = [
    { id: 1, title: 'Physics - Motion', grade: 10, size: '25 MB' },
    { id: 2, title: 'Math - Algebra', grade: 9, size: '30 MB' },
    { id: 3, title: 'Biology - Cells', grade: 8, size: '20 MB' },
    { id: 4, title: 'Chemistry - Elements', grade: 9, size: '35 MB' },
    { id: 5, title: 'Geography - India', grade: 10, size: '28 MB' }
  ];

  getLessons(): Observable<Lesson[]> {
    return of(this.lessons);
  }

  markDownloaded(id: number): void {
    const lesson = this.lessons.find(l => l.id === id);
    if (lesson) lesson.downloaded = true;
  }
}
