import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssignmentsService } from './lessons.service';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-assignments',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './lessons-assignments.component.html',
  styleUrls: ['./lessons-assignments.component.scss']
})
export class AssignmentsComponent {
  selectedLanguage = 'English';
  activeLang = 'English';
  user = { name: 'Rohan', role: 'Student' };

  constructor(
    private assignmentsService: AssignmentsService,
    private router: Router
  ) {}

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
