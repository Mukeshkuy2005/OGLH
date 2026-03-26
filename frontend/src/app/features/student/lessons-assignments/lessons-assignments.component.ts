import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssignmentsService } from '../../../core/api/assignments.service';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-assignments',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './lessons-assignments.component.html',
  styleUrls: ['./lessons-assignments.component.scss']
})
export class AssignmentsComponent implements OnInit {
  selectedLanguage = 'English';
  activeLang = 'English';
  user = { name: 'Student', role: 'Student' };
  assignments: any[] = [];
  loading = true;
  error = '';

  constructor(
    private assignmentsService: AssignmentsService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loading = true;
    this.assignmentsService.getStudentAssignments().subscribe({
      next: (data) => {
        this.assignments = data || [];
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load assignments', err);
        this.error = 'Failed to load assignments.';
        this.loading = false;
      }
    });
  }

  playAudio() {
    alert(`Playing narration in ${this.selectedLanguage}`);
  }

  toggleLanguage(lang: string) {
    this.activeLang = lang;
  }

  logout() {
    this.router.navigate(['/login']);
  }
}
