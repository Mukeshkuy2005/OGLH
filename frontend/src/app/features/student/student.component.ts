import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-student',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './student.component.html',
  styleUrl: './student.component.scss'
})
export class StudentComponent implements OnInit {
  private router = inject(Router);
  
  isCollapsed = false;
  currentPageTitle = 'Dashboard';

  ngOnInit(): void {
    // Listen for route changes to update page title
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe(() => {
      this.updatePageTitle();
    });

    this.updatePageTitle();
  }

  private updatePageTitle(): void {
    const url = this.router.url;
    if (url.includes('/dashboard')) this.currentPageTitle = 'Home Base';
    else if (url.includes('/lessons')) this.currentPageTitle = 'Active Lessons';
    else if (url.includes('/assignments')) this.currentPageTitle = 'Pending Assignments';
    else if (url.includes('/quiz')) this.currentPageTitle = 'Knowledge Checks';
    else if (url.includes('/progress')) this.currentPageTitle = 'Trophies & Stats';
    else if (url.includes('/leaderboard')) this.currentPageTitle = 'Global Leaderboard';
    else if (url.includes('/rewards')) this.currentPageTitle = 'My Rewards';
    else if (url.includes('/mini-games')) this.currentPageTitle = 'Game Zone';
    else this.currentPageTitle = 'Student Portal';
  }
}
