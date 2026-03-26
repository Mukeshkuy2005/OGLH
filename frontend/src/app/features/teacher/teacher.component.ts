import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-teacher',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './teacher.component.html',
  styleUrl: './teacher.component.scss'
})
export class TeacherComponent implements OnInit {
  private router = inject(Router);
  private authService = inject(AuthService);
  
  isCollapsed = false;
  teacherName = '';
  teacherInitial = '';
  currentPageTitle = 'Dashboard';

  ngOnInit(): void {
    const user = this.authService.getCurrentUser() as { username: string } | null;
    this.teacherName = user?.username || 'Teacher';
    this.teacherInitial = this.teacherName.charAt(0).toUpperCase();

    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe(() => {
      this.updatePageTitle();
    });

    this.updatePageTitle();
  }

  private updatePageTitle(): void {
    const url = this.router.url;
    if (url.includes('/dashboard')) this.currentPageTitle = 'Teacher Dashboard';
    else if (url.includes('/classes')) this.currentPageTitle = 'Class Management';
    else if (url.includes('/assignments')) this.currentPageTitle = 'Assignment Central';
    else if (url.includes('/lessons')) this.currentPageTitle = 'Lesson Planner';
    else if (url.includes('/class-progress')) this.currentPageTitle = 'Performance Insights';
    else this.currentPageTitle = 'Teacher Portal';
  }
}
