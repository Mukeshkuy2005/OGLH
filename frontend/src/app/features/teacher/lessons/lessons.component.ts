import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ContentService } from '../../../core/api/content.service';
import { getErrorMessage } from '../../../core/api/error.utils';

@Component({
  selector: 'app-teacher-lessons',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './lessons.component.html',
  styleUrl: './lessons.component.scss'
})
export class LessonsComponent implements OnInit {
  lessons: any[] = [];
  loading = true;
  showForm = false;
  form = { title: '', grade: 5, subject: 'Math', language: 'English', description: '', filePath: '' };
  message = '';
  error = false;

  constructor(private contentService: ContentService) {}

  ngOnInit() {
    this.loadLessons();
  }

  loadLessons() {
    this.loading = true;
    this.contentService.getLessons().subscribe({
      next: data => {
        this.lessons = data ?? [];
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  openForm() {
    this.showForm = true;
    this.message = '';
    this.error = false;
    this.form = { title: '', grade: 5, subject: 'Math', language: 'English', description: '', filePath: '' };
  }

  closeForm() {
    this.showForm = false;
  }

  createLesson() {
    if (!this.form.title.trim()) {
      this.message = 'Title is required';
      this.error = true;
      return;
    }
    this.contentService.createLesson({
      title: this.form.title.trim(),
      grade: this.form.grade,
      subject: this.form.subject,
      language: this.form.language,
      description: this.form.description || '',
      filePath: this.form.filePath || ''
    }).subscribe({
      next: () => {
        this.message = 'Lesson created successfully!';
        this.error = false;
        this.loadLessons();
        this.closeForm();
      },
      error: err => {
        this.message = getErrorMessage(err, 'Failed to create lesson');
        this.error = true;
      }
    });
  }
}
