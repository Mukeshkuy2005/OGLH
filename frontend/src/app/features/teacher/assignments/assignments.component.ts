import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssignmentsService } from './assignments.service';
import { ClassesService } from '../classes/classes.service';
import { ContentService } from '../../../core/api/content.service';
import { ProgressService } from '../../../core/api/progress.service';
import { getErrorMessage } from '../../../core/api/error.utils';
import { GamificationService } from '../../../core/api/gamification.service';

@Component({
  selector: 'app-teacher-assignments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './assignments.component.html',
  styleUrl: './assignments.component.scss'
})
export class AssignmentsComponent implements OnInit {
  assignments: any[] = [];
  classes: any[] = [];
  lessons: any[] = [];
  loading = true;
  showAssignModal = false;
  showStatusModal = false;
  assignForm = { lessonId: 0, classId: 0 };
  statusAssignmentId: number | null = null;
  statuses: any[] = [];
  gradeForm = { studentId: 0, score: 0 };
  message = '';
  error = false;

  constructor(
    private assignmentsService: AssignmentsService,
    private classesService: ClassesService,
    private contentService: ContentService,
    private progressService: ProgressService,
    private gamificationService: GamificationService
  ) {}

  ngOnInit() {
    this.loadAssignments();
    this.classesService.getAll().subscribe({ next: c => this.classes = c ?? [], error: () => {} });
    this.contentService.getLessons().subscribe({ next: l => this.lessons = l ?? [], error: () => {} });
  }

  loadAssignments() {
    this.loading = true;
    this.assignmentsService.getTeacherAssignments().subscribe({
      next: data => {
        this.assignments = data ?? [];
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  openAssignModal() {
    this.showAssignModal = true;
    this.message = '';
    this.error = false;
    this.assignForm = {
      lessonId: this.lessons[0]?.id ?? 0,
      classId: this.classes[0]?.classId ?? this.classes[0]?.id ?? 0
    };
  }

  closeAssignModal() {
    this.showAssignModal = false;
  }

  assignLesson() {
    if (!this.assignForm.lessonId || !this.assignForm.classId) {
      this.message = 'Select lesson and class';
      this.error = true;
      return;
    }
    this.assignmentsService.assignLesson(this.assignForm.lessonId, this.assignForm.classId).subscribe({
      next: () => {
        this.message = 'Lesson assigned successfully!';
        this.error = false;
        this.loadAssignments();
        this.closeAssignModal();
      },
      error: err => {
        this.message = getErrorMessage(err, 'Failed to assign lesson');
        this.error = true;
      }
    });
  }

  openStatusModal(assignmentId: number) {
    this.statusAssignmentId = assignmentId;
    this.showStatusModal = true;
    this.assignmentsService.getAssignmentStatus(assignmentId).subscribe({
      next: s => this.statuses = s ?? [],
      error: () => this.statuses = []
    });
  }

  closeStatusModal() {
    this.showStatusModal = false;
    this.statusAssignmentId = null;
  }

  gradeStudent(assignmentId: number, studentId: number, score: number) {
    if (assignmentId == null || studentId == null) return;
    this.assignmentsService.gradeAssignment(assignmentId, studentId, score).subscribe({
      next: () => {
        if (this.statusAssignmentId === assignmentId) {
          this.assignmentsService.getAssignmentStatus(assignmentId).subscribe(s => this.statuses = s ?? []);
        }
      },
      error: err => alert(getErrorMessage(err, 'Failed to grade'))
    });
  }

  generateGame(assignment: any) {
    if (!assignment || !assignment.assignmentId) return;
    
    // Optimistically update UI
    assignment.generatingGame = true;
    
    this.gamificationService.generateGame(assignment.assignmentId).subscribe({
      next: (res) => {
        alert('AI Game Generated successfully!');
        assignment.hasGame = true;
        assignment.generatingGame = false;
        this.loadAssignments();
      },
      error: (err) => {
        alert(getErrorMessage(err, 'Failed to generate AI game.'));
        assignment.generatingGame = false;
      }
    });
  }
}
