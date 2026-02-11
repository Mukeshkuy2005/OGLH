import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ClassesService } from '../../school/manage-classes/classes.service';
import { SchoolsService } from '../../../core/api/schools.service';
import { AuthService } from '../../../core/auth/auth.service';
import { getErrorMessage } from '../../../core/api/error.utils';

@Component({
  selector: 'app-teacher-classes',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './classes.component.html',
  styleUrl: './classes.component.scss'
})
export class ClassesComponent implements OnInit {
  classes: any[] = [];
  schools: { id: number; name: string }[] = [];
  loading = true;
  showForm = false;
  form = { name: '', grade: 5, subject: 'Math', schoolId: 0 };
  message = '';
  error = false;
  copiedCode = '';

  constructor(
    private classesService: ClassesService,
    private schoolsService: SchoolsService,
    private authService: AuthService
  ) {}

  ngOnInit() {
    this.loadClasses();
    this.schoolsService.getSchools().subscribe({ next: s => this.schools = s, error: () => {} });
  }

  loadClasses() {
    this.loading = true;
    this.classesService.getAll().subscribe({
      next: data => {
        this.classes = (data ?? []).map((c: any) => ({
          classId: c.classId ?? c.id,
          name: c.name ?? '',
          grade: c.grade,
          subject: c.subject,
          teacher: c.teacher ?? '—',
          students: c.students ?? 0
        }));
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  openForm() {
    this.showForm = true;
    this.message = '';
    this.error = false;
    this.form = { name: '', grade: 5, subject: 'Math', schoolId: this.schools[0]?.id ?? 0 };
  }

  closeForm() {
    this.showForm = false;
  }

  createClass() {
    if (!this.form.name.trim()) {
      this.message = 'Class name is required';
      this.error = true;
      return;
    }
    const teacherId = this.authService.getUserId();
    if (!teacherId) {
      this.message = 'You must be logged in to create a class';
      this.error = true;
      return;
    }
    if (!this.form.schoolId) {
      this.message = 'Please select a school';
      this.error = true;
      return;
    }
    this.classesService.addClass({
      name: this.form.name.trim(),
      grade: this.form.grade,
      subject: this.form.subject,
      teacherId,
      schoolId: this.form.schoolId
    }).subscribe({
      next: res => {
        this.message = res?.message || 'Class created successfully!';
        this.error = false;
        this.loadClasses();
        this.closeForm();
      },
      error: err => {
        this.message = getErrorMessage(err, 'Failed to create class');
        this.error = true;
      }
    });
  }

  deleteClass(classItem: any) {
    const id = classItem.classId ?? classItem.id;
    if (!id || !confirm(`Delete class ${classItem.name}?`)) return;
    this.classesService.deleteClass(String(id)).subscribe({
      next: () => this.loadClasses(),
      error: err => alert(getErrorMessage(err, 'Failed to delete class'))
    });
  }

  copyJoinCode(classId: number) {
    this.classesService.getJoinCode(classId).subscribe({
      next: res => {
        const code = res?.code ?? '';
        if (code && navigator.clipboard) {
          navigator.clipboard.writeText(code);
          this.copiedCode = code;
          setTimeout(() => this.copiedCode = '', 2000);
        } else {
          alert('Join code: ' + code);
        }
      },
      error: err => alert(getErrorMessage(err, 'Failed to get join code'))
    });
  }
}
