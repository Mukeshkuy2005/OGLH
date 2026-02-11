import { Injectable } from '@angular/core';
import { AssignmentsService as CoreAssignments } from '../../../core/api/assignments.service';

@Injectable({ providedIn: 'root' })
export class AssignmentsService {
  constructor(private core: CoreAssignments) {}

  getTeacherAssignments() {
    return this.core.getTeacherAssignments();
  }

  assignLesson(lessonId: number, classId: number) {
    return this.core.assignLesson(lessonId, classId);
  }

  getAssignmentStatus(assignmentId: number) {
    return this.core.getAssignmentStatus(assignmentId);
  }

  gradeAssignment(assignmentId: number, studentId: number, score: number) {
    return this.core.gradeAssignment(assignmentId, studentId, score);
  }
}
