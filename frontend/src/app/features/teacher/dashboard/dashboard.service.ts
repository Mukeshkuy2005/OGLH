import { Injectable } from '@angular/core';
import { Observable, forkJoin, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { ClassesService } from '../../school/manage-classes/classes.service';
import { AssignmentsService } from '../assignments/assignments.service';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  constructor(
    private classesService: ClassesService,
    private assignmentsService: AssignmentsService
  ) {}

  getStats(): Observable<{ totalClasses: number; totalAssignments: number }> {
    return forkJoin({
      classes: this.classesService.getAll().pipe(catchError(() => of([]))),
      assignments: this.assignmentsService.getTeacherAssignments().pipe(catchError(() => of([])))
    }).pipe(
      map(({ classes, assignments }) => ({
        totalClasses: Array.isArray(classes) ? classes.length : 0,
        totalAssignments: Array.isArray(assignments) ? assignments.length : 0
      }))
    );
  }

  getRecentClasses(): Observable<any[]> {
    return this.classesService.getAll().pipe(
      map(c => (Array.isArray(c) ? c.slice(0, 5) : [])),
      catchError(() => of([]))
    );
  }

  getRecentAssignments(): Observable<any[]> {
    return this.assignmentsService.getTeacherAssignments().pipe(
      map(a => (Array.isArray(a) ? a.slice(0, 5) : [])),
      catchError(() => of([]))
    );
  }
}
