import { Injectable } from '@angular/core';
import { ContentService } from '../../../core/api/content.service';
import { AssignmentsService as CoreAssignments } from '../../../core/api/assignments.service';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AssignmentsService {
  constructor(
    private content: ContentService,
    private coreAssignments: CoreAssignments
  ) {}

  getLessons(filters?: { grade?: number; subject?: string; language?: string }): Observable<any[]> {
    return this.content.getLessons(filters);
  }

  getLesson(id: number) {
    return this.content.getLesson(id);
  }

  assignLesson(lessonId: number, classId: number, _assignedBy?: number) {
    return this.coreAssignments.assignLesson(lessonId, classId);
  }
}
