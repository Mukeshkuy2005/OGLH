import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { ClassesService } from '../classes.service';
import { SchoolsService, SchoolUser } from '../../../../core/api/schools.service';
import { AuthService } from '../../../../core/auth/auth.service';
import { getErrorMessage } from '../../../../core/api/error.utils';

@Component({
  selector: 'app-class-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './class-form.component.html',
  styleUrls: ['./class-form.component.scss']
})
export class ClassFormComponent implements OnInit {
  schools: { id: number; name: string }[] = [];
  teachers: SchoolUser[] = [];
  classData = { name: '', grade: 1, subject: '', section: '', description: '', teacherId: 0, schoolId: 0 };
  loading = false;
  error = '';

  constructor(
    private router: Router,
    private classesService: ClassesService,
    private schoolsService: SchoolsService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.schoolsService.getSchools().subscribe({
      next: (list) => {
        this.schools = list ?? [];
        if (this.schools.length && !this.classData.schoolId) {
          const schoolId = this.authService.getSchoolId();
          this.classData.schoolId = schoolId && this.schools.some(s => s.id === schoolId)
            ? schoolId
            : this.schools[0].id;
        }
      },
      error: () => { this.schools = []; }
    });
    this.schoolsService.getUsers().subscribe({
      next: (list) => {
        this.teachers = (list ?? []).filter(u => (u.role || '').toLowerCase() === 'teacher');
        if (this.teachers.length && !this.classData.teacherId)
          this.classData.teacherId = this.teachers[0].id;
      },
      error: () => { this.teachers = []; }
    });
  }

  submit(): void {
    this.error = '';
    if (!this.classData.name?.trim()) {
      this.error = 'Class name is required';
      return;
    }
    if (!this.classData.teacherId) {
      this.error = 'Please select a teacher';
      return;
    }
    if (!this.classData.schoolId) {
      this.error = 'Please select a school';
      return;
    }
    this.loading = true;
    this.classesService.addClass({
      name: this.classData.name.trim(),
      grade: this.classData.grade,
      subject: this.classData.subject.trim() || 'General',
      section: this.classData.section.trim().toUpperCase() || undefined,
      description: this.classData.description.trim() || undefined,
      teacherId: this.classData.teacherId,
      schoolId: this.classData.schoolId
    }).subscribe({
      next: () => this.router.navigate(['/school/manage-classes']),
      error: (err) => {
        this.error = getErrorMessage(err, 'Failed to create class');
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/school/manage-classes']);
  }
}
